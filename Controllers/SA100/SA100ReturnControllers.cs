using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using MongoDB.Driver;
using Tax___Accounts_Module_Clone_Implementation.DTOs.SA100;
using Tax___Accounts_Module_Clone_Implementation.DTOs.SupplementaryForms;
using Tax___Accounts_Module_Clone_Implementation.DTOs.TaxReturn;
using Tax___Accounts_Module_Clone_Implementation.Models;
using Tax___Accounts_Module_Clone_Implementation.Models.SupplementaryForms;
using Tax___Accounts_Module_Clone_Implementation.Services;

namespace Tax___Accounts_Module_Clone_Implementation.Controllers.SA100
{
    [ApiController]
    [Route("api/{clientId}")]
    public class SA100ReturnControllers : ControllerBase
    {
        private readonly IMongoCollection<SA100Return> _returnformdata;

        public SA100ReturnControllers(MongoDbContext context)
        {
            _returnformdata = context.SA100Returns;
        }

        [Authorize(Roles = "Admin,Client")]
        [HttpPost("NewReturn")]
        public async Task<IActionResult> CreateSA100Return(
            [FromRoute] string clientId,
            [FromBody] TaxReturnDto req)
        {
            try
            {
                if (!ObjectId.TryParse(clientId, out _))
                {
                    return BadRequest(new
                    {
                        message = "Client ID is invalid."
                    });
                }

                if (req == null)
                {
                    return BadRequest(new
                    {
                        message = "Request data is required."
                    });
                }

                var rec = new SA100Return
                {
                    ClientId = clientId,
                    YearId = req.YearId,
                    RefNo = req.RefNo,
                    Description = req.Description,
                    IsSA102 = req.IsSA102
                };

                await _returnformdata.InsertOneAsync(rec);

                return Ok(new
                {
                    message = "SA100 Return created successfully.",
                    data = rec
                });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    message = "An unexpected error occurred while saving the SA100 Return.",
                    error = ex.Message
                });
            }
        }

        [Authorize(Roles = "Admin,Client")]
        [HttpPost("UpdateReturn/{returnId}")]
        public async Task<IActionResult> UpdateSA100Return(string clientId, string returnId, [FromBody] CreateSA100ReturnRequest req)
        {
            try
            {
                if (!ObjectId.TryParse(clientId, out _))
                {
                    return BadRequest(new
                    {
                        message = "Client ID is invalid."
                    });
                }

                if (!ObjectId.TryParse(returnId, out _))
                {
                    return BadRequest(new
                    {
                        message = "Return ID is invalid."
                    });
                }

                var filter = Builders<SA100Return>.Filter.Eq(
                    "_id",
                    ObjectId.Parse(returnId));

                var existingReturn = await _returnformdata
                    .Find(filter)
                    .FirstOrDefaultAsync();

                if (existingReturn == null)
                {
                    return NotFound(new
                    {
                        message = "SA100 Return not found."
                    });
                }

                var update = Builders<SA100Return>.Update
                    .Set(x => x.Description, req.Description)
                    .Set(x => x.YearId, req.YearId);

                var reuslt = await _returnformdata.UpdateOneAsync(
                    filter,
                    update);

                return Ok(new
                {
                    message = "SA100 Return updated successfully."
                });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    message = "An unexpected error occurred while updating the SA100 Return.",
                    error = ex.Message
                });
            }
        }
        [Authorize(Roles = "Admin,Client")]
        [HttpPost("DeleteReturn/{returnId}")]
        public async Task<IActionResult> DeleteSA100Return(
    [FromRoute] string clientId,
    [FromRoute] string returnId)
        {
            try
            {
                if (!ObjectId.TryParse(clientId, out _))
                {
                    return BadRequest(new
                    {
                        message = "Client ID is invalid."
                    });
                }

                if (!ObjectId.TryParse(returnId, out _))
                {
                    return BadRequest(new
                    {
                        message = "Return ID is invalid."
                    });
                }

                var filter = Builders<SA100Return>.Filter.And(
                    Builders<SA100Return>.Filter.Eq(
                        "_id",
                        ObjectId.Parse(returnId)),
                    Builders<SA100Return>.Filter.Eq(
                        x => x.ClientId,
                        clientId)
                );

                var existingReturn = await _returnformdata
                    .Find(filter)
                    .FirstOrDefaultAsync();

                if (existingReturn == null)
                {
                    return NotFound(new
                    {
                        message = "SA100 Return not found."
                    });
                }

                var result = await _returnformdata.DeleteOneAsync(filter);

                if (result.DeletedCount == 0)
                {
                    return NotFound(new
                    {
                        message = "SA100 Return could not be deleted."
                    });
                }

                return Ok(new
                {
                    message = "SA100 Return deleted successfully.",
                    returnId = returnId
                });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    message = "An unexpected error occurred while deleting the SA100 Return.",
                    error = ex.Message
                });
            }
        }

        [Authorize(Roles = "Admin,Client")]
        // write for get all returns for a client
        [HttpGet("GetReturnById/{returnId}")]
        public async Task<IActionResult> GetSA100ReturnById(
    [FromRoute] string clientId,
    [FromRoute] string returnId)
        {
            try
            {
                if (!ObjectId.TryParse(clientId, out var clientObjectId))
                {
                    return BadRequest(new
                    {
                        message = "Invalid Client ID."
                    });
                }

                if (!ObjectId.TryParse(returnId, out var returnObjectId))
                {
                    return BadRequest(new
                    {
                        message = "Invalid Return ID."
                    });
                }

                var filter = Builders<SA100Return>.Filter.And(
                    Builders<SA100Return>.Filter.Eq(
                        "_id", returnObjectId),

                    Builders<SA100Return>.Filter.Eq(
                        "ClientId", clientObjectId)
                );

                var existingReturn = await _returnformdata
                    .Find(filter)
                    .FirstOrDefaultAsync();

                if (existingReturn == null)
                {
                    return NotFound(new
                    {
                        message = "Tax Return not found for this client."
                    });
                }

                return Ok(existingReturn);
            }
            catch (Exception)
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    new
                    {
                        message = "An unexpected error occurred while retrieving the Tax Return."
                    });
            }
        }

        //get all returns for a client
        [Authorize(Roles = "Admin,Client")]
        [HttpGet("GetReturnsByClientId")]
        
        public async Task<IActionResult> GetSA100ReturnsByClientId(
    [FromRoute] string clientId)
        {
            try
            {
                if (!ObjectId.TryParse(clientId, out var clientObjectId))
                {
                    return BadRequest(new
                    {
                        message = "Invalid Client ID."
                    });
                }

                var filter = Builders<SA100Return>.Filter.Eq(
                    "ClientId",
                    clientObjectId
                );

                var existingReturns = await _returnformdata
                    .Find(filter)
                    .ToListAsync();

                return Ok(existingReturns);
            }
            catch (Exception)
            {
                return StatusCode(
                    StatusCodes.Status500InternalServerError,
                    new
                    {
                        message = "An unexpected error occurred while retrieving Tax Returns."
                    });
            }
        }


        // SA100MainFrom Add DATA
        [Authorize(Roles = "Admin,Client")]
        [HttpPost("AddMainFormData/{returnId}")]
        public async Task<IActionResult> AddMainFormData(string clientId, string returnId, [FromBody] SA100Form formData)
        {
            try
            {
                if (!ObjectId.TryParse(clientId, out _) || !ObjectId.TryParse(returnId, out _))
                {
                    return BadRequest(new
                    {
                        message = "Client ID or ReturnId  is invalid."
                    });
                }

                var filter = Builders<SA100Return>.Filter.Eq(
                    "_id",
                    ObjectId.Parse(returnId));

                var update = Builders<SA100Return>.Update.Set(
                    r => r.SA100,
                    formData);

                var result = await _returnformdata.UpdateOneAsync(
                    filter,
                    update);

                if (result.MatchedCount == 0)
                {
                    return NotFound(new
                    {
                        message = "SA100 Return not found."
                    });
                }

                return Ok(new
                {
                    message = "Main form data added successfully."
                });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    message = "An unexpected error occurred while adding the main form data.",
                    error = ex.Message
                });
            }
        }

        [Authorize(Roles = "Admin,Client")]
        [HttpPost("UpdateMainFormData/{returnId}")]
        public async Task<IActionResult> UpdateMainFormData(
    string clientId,
    string returnId,
    [FromBody] SA100Form formData)
        {
            try
            {
                if (!ObjectId.TryParse(clientId, out _))
                {
                    return BadRequest(new
                    {
                        message = "Client ID is invalid."
                    });
                }

                if (!ObjectId.TryParse(returnId, out _))
                {
                    return BadRequest(new
                    {
                        message = "Return ID is invalid."
                    });
                }

                var filter = Builders<SA100Return>.Filter.Eq(
                    "_id",
                    ObjectId.Parse(returnId));

                var existingReturn = await _returnformdata
                    .Find(filter)
                    .FirstOrDefaultAsync();

                if (existingReturn == null)
                {
                    return NotFound(new
                    {
                        message = "SA100 Return not found."
                    });
                }

                var update = Builders<SA100Return>.Update
                    .Set(x => x.SA100, formData);

                var result = await _returnformdata.UpdateOneAsync(
                    filter,
                    update);

                if (result.ModifiedCount == 0)
                {
                    return Ok(new
                    {
                        message = "No changes were made."
                    });
                }

                return Ok(new
                {
                    message = "Main form data updated successfully."
                });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    message = "An unexpected error occurred while updating the main form data.",
                    error = ex.Message
                });
            }
        }


        [Authorize(Roles = "Admin,Client")]
        [HttpPost("DeleteMainFormData/{returnId}")]
        public async Task<IActionResult> DeleteMainFormData(
    string clientId,
    string returnId)
        {
            try
            {
                if (!ObjectId.TryParse(clientId, out _))
                {
                    return BadRequest(new
                    {
                        message = "Client ID is invalid."
                    });
                }

                if (!ObjectId.TryParse(returnId, out _))
                {
                    return BadRequest(new
                    {
                        message = "Return ID is invalid."
                    });
                }

                var filter = Builders<SA100Return>.Filter.Eq(
                    "_id",
                    ObjectId.Parse(returnId));

                var existingReturn = await _returnformdata
                    .Find(filter)
                    .FirstOrDefaultAsync();

                if (existingReturn == null)
                {
                    return NotFound(new
                    {
                        message = "SA100 Return not found."
                    });
                }

                var update = Builders<SA100Return>.Update.Unset(
                    x => x.SA100);

                var result = await _returnformdata.UpdateOneAsync(
                    filter,
                    update);

                if (result.ModifiedCount == 0)
                {
                    return Ok(new
                    {
                        message = "No data found to delete."
                    });
                }

                return Ok(new
                {
                    message = "Main form data deleted successfully."
                });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    message = "An unexpected error occurred while deleting the main form data.",
                    error = ex.Message
                });
            }
        }

        [Authorize(Roles = "Admin,Client")]
        [HttpGet("GetMainFormData/{returnId}")]
        public async Task<IActionResult> GetMainFormData(
    string clientId,
    string returnId)
        {
            try
            {
                if (!ObjectId.TryParse(clientId, out _))
                {
                    return BadRequest(new
                    {
                        message = "Client ID is invalid."
                    });
                }

                if (!ObjectId.TryParse(returnId, out _))
                {
                    return BadRequest(new
                    {
                        message = "Return ID is invalid."
                    });
                }

                var sa100Return = await _returnformdata
                    .Find(Builders<SA100Return>.Filter.Eq(
                        "_id",
                        ObjectId.Parse(returnId)))
                    .FirstOrDefaultAsync();

                if (sa100Return == null)
                {
                    return NotFound(new
                    {
                        message = "SA100 Return not found."
                    });
                }

                return Ok(new
                {
                    message = "Main form data retrieved successfully.",
                    data = sa100Return.SA100
                });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, new
                {
                    message = "An unexpected error occurred while retrieving the main form data.",
                    error = ex.Message
                });
            }
        }

        [Authorize(Roles = "Admin,Client")]
        [HttpPost("SaveSA100Field/{returnId}")]
        public async Task<IActionResult> SaveSA100Field(
            string clientId,
            string returnId,
            [FromBody] SA100FieldUpdateDTO request)
        {
            try
            {
                // Validate IDs
                if (!ObjectId.TryParse(clientId, out _) ||
                    !ObjectId.TryParse(returnId, out _))
                {
                    return BadRequest(new
                    {
                        message = "Invalid client ID or return ID."
                    });
                }

                if (request == null ||
                    string.IsNullOrWhiteSpace(request.FieldName))
                {
                    return BadRequest(new
                    {
                        message = "Section and field name are required."
                    });
                }

                if (request.Value < 0)
                {
                    return BadRequest(new
                    {
                        message = "Amount cannot be negative."
                    });
                }
                string fieldPath = $@"SA100.{request.FieldName}";

                //// Allowed fields for each SA100 section
                //var allowedFields = new Dictionary<string, Dictionary<string, string>>
                //{
                //    ["income"] = new Dictionary<string, string>
                //    {
                //        ["ukTaxedInterest"] = "SA100.income.box1",
                //        ["ukUntaxedInterest"] = "SA100.income.box_1",
                //        ["foreignInterest"] = "SA100.income.box3",
                //        ["dividendIncome"] = "SA100.income.box4",
                //        ["statePension"] = "SA100.income.box4_1"
                //    },

                //    ["taxReliefs"] = new Dictionary<string, string>
                //    {
                //        ["Box1"] = "SA100.taxReliefs.box1",
                //        ["Box1_1per"] = "SA100.taxReliefs.box1_1per",
                //        ["Box1_1"] = "SA100.taxReliefs.box1_1",
                //        ["Box2"] = "SA100.taxReliefs.box2",
                //        ["Box3"] = "SA100.taxReliefs.box3",
                //        ["Box4"] = "SA100.taxReliefs.box4",
                //        ["Box5"] = "SA100.taxReliefs.box5",
                //        ["Box6"] = "SA100.taxReliefs.box6",
                //        ["Box7"] = "SA100.taxReliefs.box7",
                //        ["Box13"] = "SA100.taxReliefs.box13"
                //    }
                //};

                //// Validate section
                //if (!allowedFields.TryGetValue(
                //    request.Section,
                //    out var sectionFields))
                //{
                //    return BadRequest(new
                //    {
                //        message = "Invalid SA100 section."
                //    });

                //}

                //// Validate field name
                //if (!sectionFields.TryGetValue(
                //    request.FieldName,
                //    out var fieldPath))
                //{
                //    return BadRequest(new
                //    {
                //        message = "Invalid field name for this section."
                //    });
                //}

                // Find return belonging to the client
                var filter = Builders<SA100Return>.Filter.And(
                    Builders<SA100Return>.Filter.Eq(x => x.Id, returnId),
                    Builders<SA100Return>.Filter.Eq(x => x.ClientId, clientId)
                );

                // Update only the selected field
                var update = Builders<SA100Return>.Update
                    .Set(fieldPath, request.Value);

                var result = await _returnformdata.UpdateOneAsync(
                    filter,
                    update
                );

                if (result.MatchedCount == 0)
                {
                    return NotFound(new
                    {
                        message = "SA100 return not found for this client."
                    });
                }

                return Ok(new
                {
                    message = "SA100 field saved successfully.",
                    fieldName = request.FieldName,
                    value = request.Value
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "An error occurred while saving SA100 data.",
                    error = ex.Message
                });
            }
        }


        [Authorize(Roles = "Admin,Client")]
        [HttpGet("GetAllReturns")]
        public async Task<IActionResult> GetAllReturns(string clientId)
        {
            try
            {
                if (!ObjectId.TryParse(clientId, out _))
                {
                    return BadRequest(new
                    {
                        message = "Client ID is invalid."
                    });
                }

                var filter = Builders<SA100Return>.Filter
                    .Eq(x => x.ClientId, clientId);

                var returns = await _returnformdata
                    .Find(filter)
                    .ToListAsync();

                if (!returns.Any())
                {
                    return NotFound(new
                    {
                        message = "No tax returns found for this client."
                    });
                }

                return Ok(new
                {
                    message = "Tax returns retrieved successfully.",
                    count = returns.Count,
                    data = returns
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "An error occurred while retrieving tax returns.",
                    error = ex.Message
                });
            }
        }

        // sa102 form 

        [Authorize(Roles = "Admin,Client")]
        [HttpPost("AddSA102Form/{returnId}")]
        public async Task<IActionResult> AddSA102Form(
    string clientId,
    string returnId,
    [FromBody] AddSA102Request request)
        {
            try
            {
                if (!ObjectId.TryParse(clientId, out _) ||
                    !ObjectId.TryParse(returnId, out _))
                {
                    return BadRequest(new
                    {
                        message = "Invalid client ID or return ID."
                    });
                }

                var taxReturn = await _returnformdata
                    .Find(x => x.Id == returnId && x.ClientId == clientId)
                    .FirstOrDefaultAsync();

                if (taxReturn == null)
                    return NotFound(new { message = "Invalid return details." });

                if (string.IsNullOrWhiteSpace(request.Name))
                    return BadRequest(new { message = "Employer's name cannot be empty." });

                if (string.IsNullOrWhiteSpace(request.Description))
                    return BadRequest(new { message = "PAYE reference cannot be empty." });

                taxReturn.SA102 ??= new List<SA102Form>();

                int formId = taxReturn.SA102.Count == 0
                    ? 1
                    : taxReturn.SA102.Max(x => x.Id) + 1;

                var form = new SA102Form
                {
                    Id = formId,
                    IsDeleted = false,
                    Name = request.Name.Trim(),
                    UTR = request.Description.Trim(),
                    Box5 = request.Name.Trim(),
                    Box4 = request.Description.Trim()
                };

                taxReturn.SA102.Add(form);

                var updateResult = await _returnformdata.UpdateOneAsync(
                    x => x.Id == returnId && x.ClientId == clientId,
                    Builders<SA100Return>.Update
                        .Set(x => x.SA102, taxReturn.SA102)
                        .Set(x => x.IsSA102, true)
                );

                if (updateResult.MatchedCount == 0)
                    return NotFound(new { message = "Tax return not found." });

                return Ok(new
                {
                    message = "SA102 employer added successfully.",
                    data = form
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        [Authorize(Roles = "Admin,Client")]
        [HttpGet("GetSA102Form/{returnId}/{formId}")]
        public async Task<IActionResult> GetSA102Form(
    string clientId,
    string returnId,
    int formId)
        {
            try
            {
                if (!ObjectId.TryParse(clientId, out _) ||
                    !ObjectId.TryParse(returnId, out _))
                {
                    return BadRequest(new
                    {
                        message = "Invalid client ID or return ID."
                    });
                }

                var taxReturn = await _returnformdata
                    .Find(x => x.Id == returnId && x.ClientId == clientId)
                    .FirstOrDefaultAsync();

                if (taxReturn == null)
                    return NotFound(new { message = "Invalid return details." });

                var form = taxReturn.SA102?
                    .FirstOrDefault(x => x.Id == formId && !x.IsDeleted);

                if (form == null)
                    return NotFound(new { message = "SA102 employer details not found." });

                return Ok(new
                {
                    message = "SA102 employer details retrieved successfully.",
                    data = form
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        [Authorize(Roles = "Admin,Client")]
        [HttpPost("UpdateSA102Form/{returnId}/{formId}")]
        public async Task<IActionResult> UpdateSA102Form(
    string clientId,
    string returnId,
    int formId,
    [FromBody] SA102FormDTO request)
        {
            try
            {
                if (!ObjectId.TryParse(clientId, out _) ||
                    !ObjectId.TryParse(returnId, out _))
                {
                    return BadRequest(new
                    {
                        message = "Invalid client ID or return ID."
                    });
                }

                var taxReturn = await _returnformdata
                    .Find(x => x.Id == returnId && x.ClientId == clientId)
                    .FirstOrDefaultAsync();

                if (taxReturn == null)
                    return NotFound(new { message = "Invalid return details." });

                var form = taxReturn.SA102?
                    .FirstOrDefault(x => x.Id == formId && !x.IsDeleted);

                if (form == null)
                    return NotFound(new { message = "SA102 employer details not found." });

                form.EmpCeased = request.EmpCeased;
                form.Box4 = request.Box4;
                form.Box5 = request.Box5;
                form.Box1 = request.Box1;
                form.Box1_1 = request.Box1_1;
                form.Box2 = request.Box2;
                form.Box3 = request.Box3;
                form.Box3_1 = request.Box3_1;
                form.CL1 = request.CL1;
                form.Box6 = request.Box6;
                form.Box6_1 = request.Box6_1;
                form.Box7 = request.Box7;
                form.Box7_1 = request.Box7_1;
                form.Box7_2 = request.Box7_2;
                form.Box7_3 = request.Box7_3;
                form.Box7_4 = request.Box7_4;
                form.Box8 = request.Box8;
                form.Box8_1 = request.Box8_1;
                form.Box9 = request.Box9;
                form.Box10 = request.Box10;
                form.Box11 = request.Box11;
                form.Box12 = request.Box12;
                form.Box13 = request.Box13;
                form.Box14 = request.Box14;
                form.Box15 = request.Box15;
                form.Box16 = request.Box16;
                form.Box17 = request.Box17;
                form.Box18 = request.Box18;
                form.Box19 = request.Box19;
                form.Box20 = request.Box20;

                form.Name = request.Box5;
                form.UTR = request.Box4;

                var updateResult = await _returnformdata.UpdateOneAsync(
                    x => x.Id == returnId && x.ClientId == clientId,
                    Builders<SA100Return>.Update.Set(x => x.SA102, taxReturn.SA102)
                );

                if (updateResult.MatchedCount == 0)
                    return NotFound(new { message = "Tax return not found." });

                return Ok(new
                {
                    message = "SA102 employer details updated successfully.",
                    data = form
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }

        [Authorize(Roles = "Admin,Client")]
        [HttpPost("DeleteSA102Form/{returnId}/{formId}")]
        public async Task<IActionResult> DeleteSA102Form(
    string clientId,
    string returnId,
    int formId)
        {
            try
            {
                if (!ObjectId.TryParse(clientId, out _) ||
                    !ObjectId.TryParse(returnId, out _))
                {
                    return BadRequest(new
                    {
                        message = "Invalid client ID or return ID."
                    });
                }

                var taxReturn = await _returnformdata
                    .Find(x => x.Id == returnId && x.ClientId == clientId)
                    .FirstOrDefaultAsync();

                if (taxReturn == null)
                {
                    return NotFound(new
                    {
                        message = "Invalid return details."
                    });
                }

                var form = taxReturn.SA102?
                    .FirstOrDefault(x => x.Id == formId);

                if (form == null)
                {
                    return NotFound(new
                    {
                        message = "SA102 employer details not found."
                    });
                }

                // Permanently remove the employer
                taxReturn.SA102.Remove(form);

                var updateResult = await _returnformdata.UpdateOneAsync(
                    x => x.Id == returnId && x.ClientId == clientId,
                    Builders<SA100Return>.Update.Set(
                        x => x.SA102,
                        taxReturn.SA102
                    )
                );

                if (updateResult.MatchedCount == 0)
                {
                    return NotFound(new
                    {
                        message = "Tax return not found."
                    });
                }

                return Ok(new
                {
                    message = "SA102 employer deleted permanently."
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = ex.Message
                });
            }
        }

        [Authorize(Roles = "Admin,Client")]
        [HttpGet("GetSA102Forms/{returnId}")]
        public async Task<IActionResult> GetSA102Forms(
    string clientId,
    string returnId)
        {
            try
            {
                var taxReturn = await _returnformdata
                    .Find(x => x.Id == returnId && x.ClientId == clientId)
                    .FirstOrDefaultAsync();

                if (taxReturn == null)
                    return NotFound(new { message = "Invalid return details." });

                var forms = taxReturn.SA102?
                    .Where(x => !x.IsDeleted)
                    .ToList() ?? new List<SA102Form>();

                return Ok(new { data = forms });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }



    }
}


