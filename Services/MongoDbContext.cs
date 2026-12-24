//using MongoDB.Driver;
//using Tax___Accounts_Module_Clone_Implementation.Models;
//using Tax___Accounts_Module_Clone_Implementation.Models.Clients;

//namespace Tax___Accounts_Module_Clone_Implementation.Services
//{
//    public class MongoDbContext
//    {
//        private readonly IMongoDatabase _database;

//        pxxxxxxxxxxxxxxxxublic MongoDbContext(IConfiguration configuration)
//        {
//            var client = new MongoClient(
//                configuration["MongoDB:ConnectionString"]);

//            _database = client.GetDatabase(
//                configuration["MongoDB:DatabaseName"]);
//        }

//        public IMongoCollection<ActingOfficeUsers> Users =>
//       _database.GetCollection<ActingOfficeUsers>("ActingOfficeUsers");

//        public IMongoCollection<ClientBusiness> Clients =>
//        _database.GetCollection<ClientBusiness>("ActingOfficeClient");

//        public IMongoCollection<SA100Return> SA100Returns =>
//        _database.GetCollection<SA100Return>("SA100Returns");
//    }
//}



using MongoDB.Driver;
using Tax___Accounts_Module_Clone_Implementation.Models;
using Tax___Accounts_Module_Clone_Implementation.Models.Clients;

namespace Tax___Accounts_Module_Clone_Implementation.Services
{
    public class MongoDbContext
    {
        private readonly IMongoDatabase _database;

        public IMongoDatabase Database => _database;

        public MongoDbContext(IConfiguration configuration)
        {
            var client = new MongoClient(
                configuration["MongoDB:ConnectionString"]);

            _database = client.GetDatabase(
                configuration["MongoDB:DatabaseName"]);
        }

        public IMongoCollection<ActingOfficeUsers> Users =>
            _database.GetCollection<ActingOfficeUsers>("ActingOfficeUsers");

        public IMongoCollection<ClientBusiness> Clients =>
            _database.GetCollection<ClientBusiness>("ActingOfficeClient");

        public IMongoCollection<SA100Return> SA100Returns =>
            _database.GetCollection<SA100Return>("SA100Returns");
    }
}
