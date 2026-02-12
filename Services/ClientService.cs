using MongoDB.Driver;
using Annytab.Fortnox.Models;
using Annytab.Fortnox.Helpers;
using Microsoft.AspNetCore.Identity;

namespace Annytab.Fortnox.Services;

// This class handles clients
public class ClientService {

    #region Variables

    private readonly IMongoCollection<ClientModel> Collection;
    private readonly PasswordHasher<ClientModel> PasswordHasher;

    #endregion

    #region Constructors

    // Create a new instance
    public ClientService(MongoService mongoService, PasswordHasher<ClientModel> passwordHasher) {

        // Get a collection
        this.Collection = mongoService.GetCollection<ClientModel>("Client");
        this.PasswordHasher = passwordHasher;

    } // End of the constructor

    #endregion

    #region Add methods

    // Add a document
    public async Task Add(ClientModel model) {

        // Create a document and update the model by reference
        await this.Collection.InsertOneAsync(model);

    } // End of the Add method

    #endregion

    #region Update methods

    // Update an document atomically
    public async Task<UpdateResult> UpdateAtomic(FilterDefinition<ClientModel> query, UpdateDefinition<ClientModel> update) {

        // Update a document
        return await this.Collection.UpdateOneAsync(query, update);

    } // End of the UpdateAtomic method

    // Update a document by replacement
    public async Task Update(string id, ClientModel model) {

        // Parse object id
        MongoDB.Bson.ObjectId object_id;
        MongoDB.Bson.ObjectId.TryParse(id, out object_id);

        // Create a query
        FilterDefinition<ClientModel> query = Builders<ClientModel>.Filter.Eq("Id", object_id);

        // Replace the document
        await this.Collection.ReplaceOneAsync(query, model);

    } // End of the Update method

    #endregion

    #region Get methods

    // Get one by id
    public async Task<ClientModel> GetOneById(string id) {

        // Parse object id
        MongoDB.Bson.ObjectId object_id;
        MongoDB.Bson.ObjectId.TryParse(id, out object_id);

        // Create a filter
        FilterDefinition<ClientModel> query = Builders<ClientModel>.Filter.Eq("Id", object_id);

        // Return a document
        return await this.Collection.Find(query).FirstOrDefaultAsync();

    } // End of the GetOneById method

    // Get one by email
    public async Task<ClientModel> GetOneByEmail(string email) {

        // Create a query
        FilterDefinition<ClientModel> query = Builders<ClientModel>.Filter.Eq("Email", email);

        // Return a document
        return await this.Collection.Find(query).FirstOrDefaultAsync();

    } // End of the GetOneByEmail method

    // Get a list with documents
    public async Task<List<ClientModel>> GetList(string sf, string so, int pz, string next) {

        FilterDefinitionBuilder<ClientModel> filterBuilder = Builders<ClientModel>.Filter;
        FilterDefinition<ClientModel> query = (so == "DESC" && next != "" ? filterBuilder.Lt(sf, this.GetFilterValue(sf, next)) : filterBuilder.Gt(sf, this.GetFilterValue(sf, next)));
        SortDefinition<ClientModel> sort = (so == "DESC" ? Builders<ClientModel>.Sort.Descending(sf) : Builders<ClientModel>.Sort.Ascending(sf));

        // Find documents
        return await this.Collection.Find(query).Sort(sort).Limit(pz).ToListAsync();

    } // End of the GetList method

    // Get a list with documents by keywords
    public async Task<List<ClientModel>> GetBySearch(string kw, string sf, string so, int pz, string next) {

        FilterDefinitionBuilder<ClientModel> filterBuilder = Builders<ClientModel>.Filter;
        FilterDefinition<ClientModel> query = filterBuilder.Text(kw) & (so == "DESC" && next != "" ? filterBuilder.Lt(sf, this.GetFilterValue(sf, next)) : filterBuilder.Gt(sf, this.GetFilterValue(sf, next)));
        SortDefinition<ClientModel> sort = (so == "DESC" ? Builders<ClientModel>.Sort.Descending(sf) : Builders<ClientModel>.Sort.Ascending(sf));

        // Find documents
        return await this.Collection.Find(query).Sort(sort).Limit(pz).ToListAsync();

    } // End of the GetBySearch method

    #endregion

    #region Delete methods

    // Delete a document
    public async Task Delete(string id) {

        // Parse object id
        MongoDB.Bson.ObjectId object_id;
        MongoDB.Bson.ObjectId.TryParse(id, out object_id);

        // Create a query
        FilterDefinition<ClientModel> query = Builders<ClientModel>.Filter.Eq("Id", object_id);

        // Delete a document
        await this.Collection.DeleteOneAsync(query);

    } // End of the Delete method

    #endregion

    #region Helper methods

    // Get a filter value
    private dynamic GetFilterValue(string name, string value) {

        if(name == "Id") {
            MongoDB.Bson.ObjectId object_id;
            MongoDB.Bson.ObjectId.TryParse(value, out object_id);
            return object_id;
        }
        else if (name == "AddedDate" || name == "UpdatedDate") {
            DateTime result = DateTime.MinValue;
            DateTime.TryParse(value, out result);
            return result;
        }
        else {
            return value;
        }

    } // End of the GetFilterValue method

    #endregion

    #region Authorization methods

    // Validates a password for a user
    public async Task<bool> ValidatePassword(ClientModel model, string password) {

        // Make sure that the model not is null
        if(model == null) {
            return false;
        }

        // Hash Passwor

        // Validate the password
        PasswordVerificationResult verificationResult = this.PasswordHasher.VerifyHashedPassword(model, model.Password.GetValueOrDefault(), password);

        // Respond to the verification result
        if (verificationResult == PasswordVerificationResult.Success) {
            return true;
        }
        else if (verificationResult == PasswordVerificationResult.SuccessRehashNeeded) {
            model.Password = this.PasswordHasher.HashPassword(model, password);
            await this.Update(model.Id!, model);
            return true;
        }
        else {
            return false;
        }

    } // End of the ValidatePassword method

    #endregion

} // End of the class