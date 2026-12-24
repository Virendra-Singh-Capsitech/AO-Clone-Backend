using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using MongoDB.Driver;

using Tax___Accounts_Module_Clone_Implementation.DTOs.Business;
using Tax___Accounts_Module_Clone_Implementation.Models.Clients;
using Tax___Accounts_Module_Clone_Implementation.Services;

namespace Tax___Accounts_Module_Clone_Implementation.Controllers.BusinessClient
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClientControllers : ControllerBase
    {
        private readonly IMongoCollection<ClientBusiness> _clients;
        private readonly IMongoCollection<BsonDocument> _counters;

        public ClientControllers(
            MongoDbContext context,
            IMongoDatabase database)
        {
            _clients = context.Clients;

            _counters = database.GetCollection<BsonDocument>(
                "ClientCounters"
            );
        }

        // ================= ADD CLIENT =================
        [Authorize(Roles = "Admin,Client")]
        [HttpPost("add")]
        public async Task<IActionResult> AddClient(
            [FromBody] BusinessClientDto dto)
        {
            try
            {
                // Validate request
                if (dto == null)
                {
                    return BadRequest(new
                    {
                        message = "Request data is required."
                    });
                }

                // ================= BUSINESS VALIDATION =================

                if (string.IsNullOrWhiteSpace(dto.BusinessName))
                {
                    return BadRequest(new
                    {
                        message = "Business name is required."
                    });
                }

                if (string.IsNullOrWhiteSpace(dto.BusinessType))
                {
                    return BadRequest(new
                    {
                        message = "Business type is required."
                    });
                }

                // ================= EMAIL VALIDATION =================

                if (!string.IsNullOrWhiteSpace(dto.Email) &&
                    !System.Net.Mail.MailAddress.TryCreate(
                        dto.Email.Trim(),
                        out _))
                {
                    return BadRequest(new
                    {
                        message = "Invalid email address."
                    });
                }

                string email =
                    dto.Email?.Trim().ToLowerInvariant() ?? "";

                // ================= ENUM VALIDATION =================

                if (!Enum.IsDefined(typeof(PhoneType), dto.PhoneType))
                {
                    return BadRequest(new
                    {
                        message =
                            "Invalid phone type. Allowed values: Work, Home, Mobile, Direct."
                    });
                }

                if (!Enum.IsDefined(typeof(EmailType), dto.EmailType))
                {
                    return BadRequest(new
                    {
                        message =
                            "Invalid email type. Allowed values: Work, Home."
                    });
                }

                // ================= CONTACT MODE =================

                string contactMode =
                    string.IsNullOrWhiteSpace(dto.ContactMode)
                        ? "New"
                        : dto.ContactMode.Trim();

                if (!new[] { "New", "Existing" }
                    .Contains(
                        contactMode,
                        StringComparer.OrdinalIgnoreCase))
                {
                    return BadRequest(new
                    {
                        message = "Contact mode must be New or Existing."
                    });
                }

                if (contactMode.Equals(
                        "Existing",
                        StringComparison.OrdinalIgnoreCase) &&
                    string.IsNullOrWhiteSpace(dto.ExistingContactId))
                {
                    return BadRequest(new
                    {
                        message = "Existing contact ID is required."
                    });
                }

                // ================= DUPLICATE EMAIL CHECK =================

                if (!string.IsNullOrWhiteSpace(email))
                {
                    var existingClient = await _clients
                        .Find(c => c.Email == email)
                        .FirstOrDefaultAsync();

                    if (existingClient != null)
                    {
                        return Conflict(new
                        {
                            message = "Email is already registered."
                        });
                    }
                }

                // ================= GENERATE CLIENT REFERENCE =================

                var filter = Builders<BsonDocument>.Filter.Eq(
                    "_id",
                    "ClientReference"
                );

                var update = Builders<BsonDocument>.Update.Inc(
                    "Sequence",
                    1
                );

                var options =
                    new FindOneAndUpdateOptions<BsonDocument>
                    {
                        IsUpsert = true,
                        ReturnDocument = ReturnDocument.After
                    };

                var counter =
                    await _counters.FindOneAndUpdateAsync(
                        filter,
                        update,
                        options
                    );

                long sequence = counter["Sequence"].ToInt64();

                string clientReference = $"SA-{sequence:D2}";

                // ================= CREATE CLIENT =================

                var client = new ClientBusiness
                {
                    ClientReference = clientReference,

                    BusinessName = dto.BusinessName.Trim(),
                    BusinessType = dto.BusinessType.Trim(),

                    // Existing contact fields
                    ContactPerson = dto.ContactPerson?.Trim() ?? "",
                    ContactNumber = dto.ContactNumber?.Trim() ?? "",
                    Email = email,
                    Notes = dto.Notes?.Trim() ?? "",

                    // New contact fields
                    FirstName = dto.FirstName?.Trim() ?? "",
                    LastName = dto.LastName?.Trim() ?? "",
                    Alias = dto.Alias?.Trim() ?? "",
                    Designation = dto.Designation?.Trim() ?? "",
                    Mode = dto.Mode?.Trim() ?? "",

                    // Enum fields
                    PhoneType = dto.PhoneType,
                    EmailType = dto.EmailType,

                    // Contact details
                    ContactMode = contactMode,
                    ExistingContactId = dto.ExistingContactId,

                    // Business status
                    Status = "Active",

                    // Timestamps
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                // ================= CONTACT PERSON =================

                if (string.IsNullOrWhiteSpace(client.ContactPerson))
                {
                    client.ContactPerson = string.Join(
                        " ",
                        new[]
                        {
                            client.FirstName,
                            client.LastName
                        }
                        .Where(x => !string.IsNullOrWhiteSpace(x))
                    );
                }

                // ================= SAVE CLIENT =================

                await _clients.InsertOneAsync(client);

                return Ok(new
                {
                    message = "Client registered successfully.",
                    clientId = client.Id,
                    clientReference = client.ClientReference
                });
            }
            catch (MongoWriteException ex)
                when (ex.WriteError.Category ==
                      ServerErrorCategory.DuplicateKey)
            {
                return Conflict(new
                {
                    message =
                        "A client with the same unique details already exists."
                });
            }
            catch (Exception)
            {
                return StatusCode(500, new
                {
                    message =
                        "An unexpected error occurred while creating the client."
                });
            }
        }

        // ================= DELETE CLIENT =================
        [Authorize(Roles = "Admin,Client")]
        [HttpPost("delete")]
        public async Task<IActionResult> DeleteClient(
            [FromQuery] string id)
        {
            try
            {
                if (!ObjectId.TryParse(id, out _))
                {
                    return BadRequest(new
                    {
                        message = "Invalid Client ID."
                    });
                }

                var result = await _clients.DeleteOneAsync(
                    c => c.Id == id
                );

                if (result.DeletedCount == 0)
                {
                    return NotFound(new
                    {
                        message = "Client not found."
                    });
                }

                return Ok(new
                {
                    message = "Client deleted successfully.",
                    deletedClientId = id
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message =
                        "An unexpected error occurred while deleting the client.",
                    error = ex.Message
                });
            }
        }

        // ================= GET CLIENT BY ID =================
        [Authorize(Roles = "Admin,Client")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetClientById(string id)
        {
            try
            {
                if (!ObjectId.TryParse(id, out _))
                {
                    return BadRequest(new
                    {
                        message = "Invalid Client ID."
                    });
                }

                var client = await _clients
                    .Find(c => c.Id == id)
                    .FirstOrDefaultAsync();

                if (client == null)
                {
                    return NotFound(new
                    {
                        message = "Client not found."
                    });
                }

                return Ok(client);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message =
                        "An unexpected error occurred while retrieving the client.",
                    error = ex.Message
                });
            }
        }

        // ================= GET ALL CLIENTS =================

        [HttpGet("all")]
        public async Task<IActionResult> GetAllClients(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10)
        {
            try
            {
                // Validate pagination
                if (pageNumber < 1 ||
                    pageSize < 1 ||
                    pageSize > 100)
                {
                    return BadRequest(new
                    {
                        message = "Invalid pagination parameters."
                    });
                }

                // Total clients
                var totalRecords =
                    await _clients.CountDocumentsAsync(_ => true);

                // Calculate total pages
                var totalPages = (long)Math.Ceiling(
                    (double)totalRecords / pageSize
                );

                // Fetch paginated clients
                var clients = await _clients
                    .Find(_ => true)
                    .SortBy(x => x.Id)
                    .Skip((pageNumber - 1) * pageSize)
                    .Limit(pageSize)
                    .ToListAsync();

                return Ok(new
                {
                    data = clients,
                    pageNumber,
                    pageSize,
                    totalRecords,
                    totalPages
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message =
                        "An error occurred while retrieving clients.",
                    error = ex.Message
                });
            }
        }

        // ================= UPDATE CLIENT =================
        [Authorize(Roles = "Admin,Client")]
        [HttpPost("update")]
        public async Task<IActionResult> UpdateClient(
            [FromBody] ClientBusiness client)
        {
            try
            {
                if (client == null || string.IsNullOrWhiteSpace(client.Id))
                {
                    return BadRequest(new
                    {
                        message = "Client ID is required."
                    });
                }

                if (!ObjectId.TryParse(client.Id, out _))
                {
                    return BadRequest(new
                    {
                        message = "Invalid Client ID."
                    });
                }

                var existingClient = await _clients
                    .Find(c => c.Id == client.Id)
                    .FirstOrDefaultAsync();

                if (existingClient == null)
                {
                    return NotFound(new
                    {
                        message = "Client not found."
                    });
                }

                if (!string.IsNullOrWhiteSpace(client.Email) &&
                    !System.Net.Mail.MailAddress.TryCreate(
                        client.Email.Trim(),
                        out _))
                {
                    return BadRequest(new
                    {
                        message = "Invalid email address."
                    });
                }

                string email = client.Email?.Trim().ToLowerInvariant() ?? "";

                if (!string.IsNullOrWhiteSpace(email))
                {
                    var duplicateEmail = await _clients
                        .Find(c => c.Email == email && c.Id != client.Id)
                        .FirstOrDefaultAsync();

                    if (duplicateEmail != null)
                    {
                        return Conflict(new
                        {
                            message = "Email is already registered."
                        });
                    }
                }

                var update = Builders<ClientBusiness>.Update
                    .Set(c => c.FirstName, client.FirstName?.Trim() ?? "")
                    .Set(c => c.LastName, client.LastName?.Trim() ?? "")
                    .Set(c => c.ContactNumber, client.ContactNumber?.Trim() ?? "")
                    .Set(c => c.Email, email)
                    .Set(c => c.ContactPerson, client.ContactPerson?.Trim() ?? "")
                    .Set(c => c.UpdatedAt, DateTime.UtcNow);

                await _clients.UpdateOneAsync(
                    c => c.Id == client.Id,
                    update
                );

                return Ok(new
                {
                    message = "Client information updated successfully."
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "An unexpected error occurred while updating the client.",
                    error = ex.Message
                });
            }
        }
    }
}