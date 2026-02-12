using MongoDB.Driver;
using Microsoft.Extensions.Options;
using Annytab.Fortnox.Options;
using Annytab.Fortnox.Models;

namespace Annytab.Fortnox.Services;

// This class manages the database
public class MongoService {

    #region Variables
    private readonly ILogger<MongoService> Logger;
    private readonly IMongoDatabase Database;
    private readonly CreateCollectionOptions CollectionOptions;

    #endregion

    #region Constructors

    // Create a new instance
    public MongoService(ILogger<MongoService> logger, IOptions<MongoDatabaseOptions> mongoDatabaseOptions) {

        // Create a logger
        this.Logger = logger;

        // Get a client
        IMongoClient Client = new MongoClient(mongoDatabaseOptions.Value.ConnectionString);

        // Get a database
        this.Database = Client.GetDatabase(mongoDatabaseOptions.Value.DatabaseName);

        // Create a collation
        this.CollectionOptions = new CreateCollectionOptions {
            Capped = false,
            Collation = new Collation("sv", false, CollationCaseFirst.Upper, CollationStrength.Tertiary, true, 
                CollationAlternate.NonIgnorable, CollationMaxVariable.Punctuation, false, false)
        };
        
    } // End of the constructor

    #endregion

    #region Methods

    // Get a collection
    public IMongoCollection<TDocument> GetCollection<TDocument>(string name) {

        // Return the collection
        return this.Database.GetCollection<TDocument>(name);

    } // End of the GetCollection method

    // Create indexes
    public async Task<string> CreateIndexes() {

        // Create a string to return
        string result = "--- START: Create Indexes ---" + Environment.NewLine;

        // Clients
        IMongoCollection<ClientModel> ClientCollection = this.GetCollection<ClientModel>("Client");
        await ClientCollection.Indexes.DropAllAsync();
        result += "Client: " + await ClientCollection.Indexes.CreateOneAsync(new CreateIndexModel<ClientModel>(
            Builders<ClientModel>.IndexKeys.Ascending("Email"), 
            new CreateIndexOptions{
            Name = "idx_email",
            Unique = false,
            Sparse = false
        })) + Environment.NewLine;

        // Write end of message
        result += "--- END: Create Indexes ---";

        // Return the result
        return result;

    } // End of the CreateIndexes method

    #endregion

} // End of the class