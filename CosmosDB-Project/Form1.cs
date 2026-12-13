using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CosmosDB_Project.Models;
using Microsoft.Azure.Cosmos;
using Microsoft.VisualStudio.Utilities;



namespace CosmosDB_Project
{

    public partial class Form1 : Form
    {


        //get the developer ID and full name from the app.config file
        private string developerID = ConfigurationManager.AppSettings["DeveloperID"];
        private string developerFullName = ConfigurationManager.AppSettings["DeveloperFullName"];
        private string developerEmail = ConfigurationManager.AppSettings["DeveloperEmail"];
        //get the Cosmos DB connection data from the app.config file
        private string connectionSourceE = ConfigurationManager.AppSettings["ConnectionSRCE"];
        private string cosmosDBURIE = ConfigurationManager.AppSettings["URIE"];
        private string cosmosDBKeyE = ConfigurationManager.AppSettings["PrimaryKeyE"];

        private string connectionSourceP = ConfigurationManager.AppSettings["ConnectionSRCP"];
        private string cosmosDBURIP = ConfigurationManager.AppSettings["URIP"];
        private string cosmosDBKeyP = ConfigurationManager.AppSettings["PrimaryKeyP"];

        private string DB_URI;
        private string DB_Key;


        private CosmosClient MyCosmosClient;
        public Form1()
        {
            InitializeComponent();
        }
        //Event handler for the Form1 load event
        private void Form1_Load(object sender, EventArgs e)
        {
            textBoxDevID.Text = developerID;
            textBoxDevName.Text = developerFullName;
            textBoxDevEmail.Text = developerEmail;
            btn_CreateCosmosClient.Enabled = false;

        }

        //Event handler for the btn_CreateCosmosClient button click event
        private async void btn_CreateCosmosClient_Click(object sender, EventArgs e)
        {
            try
            {
                if (comboBoxConnectionSRC.SelectedItem?.ToString() == "Emulator")
                {
                    CosmosClientOptions options = new CosmosClientOptions
                    {
                        ConnectionMode = ConnectionMode.Gateway,
                        LimitToEndpoint = true
                    };

                    MyCosmosClient = new CosmosClient(cosmosDBURIE, cosmosDBKeyE, options);
                }
                else if (comboBoxConnectionSRC.SelectedItem?.ToString() == "Azure Portal")
                {

                }



                MessageBox.Show("Cosmos Client and database created successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                btn_CreateCosmosClient.Enabled = false;

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error creating Cosmos DB: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        //Event handler for the btn_CreateDataInCloud button click event
        private async void btn_CreateDataInCloud_Click(object sender, EventArgs e)
        {
            if (MyCosmosClient == null)
            {
                MessageBox.Show("Cosmos Client is not created. Please create the client first.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            string dbNameToCreate = textBoxDatabaseNameToCreate.Text;
            string containerNameToCreate = textBoxContainerNameToCreate.Text;
            if (string.IsNullOrEmpty(dbNameToCreate))
            {
                MessageBox.Show("Database name cannot be empty.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (string.IsNullOrEmpty(containerNameToCreate))
            {
                MessageBox.Show("Container name cannot be empty.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            await createDBandContainerInCloudAsync(dbNameToCreate, containerNameToCreate);
        }
        //create a database and a container in the cloud account.
        private async Task createDBandContainerInCloudAsync(string dbNameToCreate, string containerNameToCreate)
        {
            //MessageBox.Show("Creating " + dbNameToCreate + " database and " + containerNameToCreate + " container in the cloud...");
            DatabaseResponse databaseResponse =
               await MyCosmosClient.CreateDatabaseIfNotExistsAsync(dbNameToCreate);

            System.Net.HttpStatusCode statusCode = databaseResponse.StatusCode;
            if (statusCode == System.Net.HttpStatusCode.Created)
            {
                MessageBox.Show("Database " + dbNameToCreate + " created successfully in the cloud!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else if (statusCode == System.Net.HttpStatusCode.OK)
            {
                MessageBox.Show("Database " + dbNameToCreate + " already exists in the cloud!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            Database dbObj = databaseResponse.Database;
            ContainerResponse containerResponse =
                await dbObj.CreateContainerIfNotExistsAsync(containerNameToCreate, "/id");

            statusCode = containerResponse.StatusCode;
            if (statusCode == System.Net.HttpStatusCode.Created)
            {
                MessageBox.Show("Container " + containerNameToCreate + " created successfully in " + dbNameToCreate + "!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else if (statusCode == System.Net.HttpStatusCode.OK)
            {
                MessageBox.Show("Container " + containerNameToCreate + " already exists in " + dbNameToCreate + "!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }


        //Event handler for the comboBoxConnectionSRC selection change event
        private void comboBoxConnectionSRC_SelectedIndexChanged(object sender, EventArgs e)
        {

            btn_CreateCosmosClient.Enabled = false;
            if (comboBoxConnectionSRC.SelectedItem?.ToString() == "Emulator")
            {
                DB_URI = ConfigurationManager.AppSettings["URIE"];
                DB_Key = ConfigurationManager.AppSettings["PrimaryKeyE"];
                textBoxURI.Text = DB_URI;
                textBoxPrimaryKey.Text = DB_Key;
            }
            else if (comboBoxConnectionSRC.SelectedItem?.ToString() == "Azure Portal")
            {
                DB_URI = ConfigurationManager.AppSettings["URIP"];
                DB_Key = ConfigurationManager.AppSettings["PrimaryKeyP"];
                textBoxURI.Text = DB_URI;
                textBoxPrimaryKey.Text = DB_Key;
            }
            btn_CreateCosmosClient.Enabled = true;
        }

        //get the names of the databases in the cloud account.
        private async void btn_GetDBsNamesFromCloud_Click(object sender, EventArgs e)
        {
            if (MyCosmosClient == null)
            {
                MessageBox.Show("Cosmos Client is not created. Please create the client first.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            comboBox_DBsNamesFromCloud.DataSource = await getDBsNamesFromCloudAccountAsync();
        }
        private async Task<List<string>> getDBsNamesFromCloudAccountAsync()
        {
            List<string> dbNamesList = new List<string>();
            FeedIterator<DatabaseProperties> dbIterator =
                MyCosmosClient.GetDatabaseQueryIterator<DatabaseProperties>();
            while (dbIterator.HasMoreResults)
            {
                foreach (DatabaseProperties dbProp in await dbIterator.ReadNextAsync())
                {
                    dbNamesList.Add(dbProp.Id);
                }
            }
            return dbNamesList;
        }

        //get the number of databases in the cloud account.
        private async void btn_CountDBsInCloud_Click(object sender, EventArgs e)
        {
            if (MyCosmosClient == null)
            {
                MessageBox.Show("Cosmos Client is not created. Please create the client first.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int numberOfDBs = await CountDBsInCloudAccountAsync();
            textBox_DBsCount.Text = numberOfDBs.ToString();
        }
        private async Task<int> CountDBsInCloudAccountAsync()
        {
            int dbCount = 0;
            FeedIterator<DatabaseProperties> dbIterator =
               MyCosmosClient.GetDatabaseQueryIterator<DatabaseProperties>();
            while (dbIterator.HasMoreResults)
            {
                foreach (DatabaseProperties dbProp in await dbIterator.ReadNextAsync())
                    dbCount++;
            }
            return dbCount;
        }

        //get the number of the tables in the specified database.
        //With the format: DatabaseName.TableName.
        private async void btn_GetTablesNamesFromCloud_Click(object sender, EventArgs e)
        {
            if (MyCosmosClient == null)
            {
                MessageBox.Show("Cosmos Client is not created. Please create the client first.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            comboBox_TablesNamesFromCloud.DataSource = await getTablesNamesFromCloudAccountAsync();
        }
        private async Task<List<string>> getTablesNamesFromCloudAccountAsync()
        {
            List<string> dbNames = new List<string>();
            FeedIterator<DatabaseProperties> dbIterator =
                MyCosmosClient.GetDatabaseQueryIterator<DatabaseProperties>();
            while (dbIterator.HasMoreResults)
            {
                foreach (DatabaseProperties dbProp in await dbIterator.ReadNextAsync())
                {
                    Database databaseRefObj = MyCosmosClient.GetDatabase(dbProp.Id);
                    FeedIterator<ContainerProperties> tablesIterator =
                        databaseRefObj.GetContainerQueryIterator<ContainerProperties>();
                    int tableCount = 0;
                    while (tablesIterator.HasMoreResults)
                    {
                        foreach (ContainerProperties tableProp in await tablesIterator.ReadNextAsync())
                        {
                            tableCount++;
                        }
                    }
                    dbNames.Add($"{dbProp.Id} = {tableCount} Tables");
                }
            }
            return dbNames;
        }


        //get the number of tables in the cloud account.
        private async void btn_CountTablesInCloud_Click(object sender, EventArgs e)
        {
            if (MyCosmosClient == null)
            {
                MessageBox.Show("Cosmos Client is not created. Please create the client first.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int numberOfTables = await CountTablesInCloudAccountAsync();
            textBox_TablesCount.Text = numberOfTables.ToString();
        }
        private async Task<int> CountTablesInCloudAccountAsync()
        {
            int tableCount = 0;
            FeedIterator<DatabaseProperties> dbIterator =
                MyCosmosClient.GetDatabaseQueryIterator<DatabaseProperties>();
            while (dbIterator.HasMoreResults)
            {
                foreach (DatabaseProperties dbProp in await dbIterator.ReadNextAsync())
                {
                    Database databaseRefObj = MyCosmosClient.GetDatabase(dbProp.Id);
                    FeedIterator<ContainerProperties> tablesIterator =
                        databaseRefObj.GetContainerQueryIterator<ContainerProperties>();
                    while (tablesIterator.HasMoreResults)
                    {
                        foreach (ContainerProperties tableProp in await tablesIterator.ReadNextAsync())
                        {
                            tableCount++;
                        }
                    }
                }
            }
            return tableCount;
        }

        //Event handler for the btn_getDBsT9 button click event
        private async void btn_getDBsT9_Click(object sender, EventArgs e)
        {

            comboBox_ResultT9.DataSource = null;
            //Read the info from screen.
            string userPrefix = textBox_PrefixStrT9.Text;
            if (userPrefix.Length == 0)
            {
                MessageBox.Show("Please enter a prefix string to search for databases.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else if (MyCosmosClient == null)
            {
                MessageBox.Show("Cosmos Client is not created. Please create the client first.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            comboBox_ResultT9.DataSource = await getDBsNamesWithPrefixT7Async(userPrefix);
            if (comboBox_ResultT9.Items.Count == 0)
            {
                MessageBox.Show("No databases found with the specified prefix.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        private async Task<List<string>> getDBsNamesWithPrefixT7Async(string userPrefix)
        {
            List<string> dbNamesList = new List<string>();
            FeedIterator<DatabaseProperties> dbIterator =
                MyCosmosClient.GetDatabaseQueryIterator<DatabaseProperties>();
            while (dbIterator.HasMoreResults)
            {
                foreach (DatabaseProperties dbProp in await dbIterator.ReadNextAsync())
                {
                    if (dbProp.Id.StartsWith(userPrefix))
                    {
                        dbNamesList.Add(dbProp.Id);
                    }
                }
            }
            return dbNamesList;
        }

        //Event handler for the btn_CheckIfExist button click event
        private void btn_CheckIfExist_Click(object sender, EventArgs e)
        {
            string userInput = textBox_IDInput.Text;
            if (string.IsNullOrEmpty(userInput))
            {
                MessageBox.Show("Please enter a database name to check.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else if (MyCosmosClient != null)
            {
                CheckDatabaseExistenceAsync(userInput);
            }
            else
            {
                MessageBox.Show("Cosmos Client is not created. Please create the client first.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void CheckDatabaseExistenceAsync(string userInput)
        {
            FeedIterator<DatabaseProperties> dbIterator =
                MyCosmosClient.GetDatabaseQueryIterator<DatabaseProperties>();
            while (dbIterator.HasMoreResults)
            {
                foreach (DatabaseProperties dbProp in dbIterator.ReadNextAsync().Result)
                {
                    if (dbProp.Id.CompareTo(userInput) == 0)
                    {
                        MessageBox.Show("Database exists.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                }
            }
            MessageBox.Show("Database does not exist.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        //Event handler for the btn_GetDBsWithTable button click event
        private async void btn_GetDBsWithTable_Click(object sender, EventArgs e)
        {
            if (MyCosmosClient == null)
            {
                MessageBox.Show("Cosmos Client is not created. Please create the client first.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            string userInputTableName = textBox_FindDBWithTableInput.Text;
            comboBox_GetDBsWithTable.DataSource = await getDBsWithTableAsync(userInputTableName);
        }
        private async Task<List<string>> getDBsWithTableAsync(string userInputTableName)
        {
            List<string> dbNames = new List<string>();
            FeedIterator<DatabaseProperties> dbIterator =
                MyCosmosClient.GetDatabaseQueryIterator<DatabaseProperties>();
            while (dbIterator.HasMoreResults)
            {
                foreach (DatabaseProperties dbProp in await dbIterator.ReadNextAsync())
                {
                    Database databaseRefObj = MyCosmosClient.GetDatabase(dbProp.Id);
                    FeedIterator<ContainerProperties> tablesIterator =
                        databaseRefObj.GetContainerQueryIterator<ContainerProperties>();
                    while (tablesIterator.HasMoreResults)
                    {
                        foreach (ContainerProperties tableProp in await tablesIterator.ReadNextAsync())
                        {
                            if (tableProp.Id.CompareTo(userInputTableName) == 0)
                            {
                                dbNames.Add(dbProp.Id);
                            }
                        }
                    }

                }
            }
            if (dbNames.Count == 0)
            {
                dbNames.Add("No databases found with the specified table.");
            }
            return dbNames;
        }
        //Event handler for the btn_GetDBsWithTableAmount button click event
        private async void btn_GetDBsWithTableAmount_Click(object sender, EventArgs e)
        {
            if (MyCosmosClient == null)
            {
                MessageBox.Show("Cosmos Client is not created. Please create the client first.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            string userInputTableName = textBox_FindDBWithTableAmountInput.Text;
            if (!int.TryParse(userInputTableName, out int tableAmount))
            {
                MessageBox.Show("Please enter a valid integer for the table amount.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            comboBox_GetDBsWithTableAmount.DataSource = await getDBsWithTableAmountAsync(userInputTableName);
        }

        private async Task<List<string>> getDBsWithTableAmountAsync(string userInputTableName)
        {
            List<string> dbNames = new List<string>();
            FeedIterator<DatabaseProperties> dbIterator =
                MyCosmosClient.GetDatabaseQueryIterator<DatabaseProperties>();
            while (dbIterator.HasMoreResults)
            {
                foreach (DatabaseProperties dbProp in await dbIterator.ReadNextAsync())
                {
                    int countDBsInCloudAccountAsync = 0;
                    Database databaseRefObj = MyCosmosClient.GetDatabase(dbProp.Id);
                    FeedIterator<ContainerProperties> tablesIterator =
                        databaseRefObj.GetContainerQueryIterator<ContainerProperties>();
                    while (tablesIterator.HasMoreResults)
                    {
                        foreach (ContainerProperties tableProp in await tablesIterator.ReadNextAsync())
                        {
                            countDBsInCloudAccountAsync++;
                        }
                    }
                    if (countDBsInCloudAccountAsync == int.Parse(userInputTableName))
                    {
                        dbNames.Add(dbProp.Id);
                    }
                }
            }
            if (dbNames.Count == 0)
            {
                dbNames.Add("No databases found with the specified table amount.");
            }
            return dbNames;
        }

        private async void btn_GetDBsForT15_Click(object sender, EventArgs e)
        {
            if (MyCosmosClient == null)
            {
                MessageBox.Show("Cosmos Client is not created. Please create the client first.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            comboBox_T15Output.DataSource = await getDBsT15Async();
        }

        private async Task<object> getDBsT15Async()
        {
            List<string> dbNames = new List<string>();
            FeedIterator<DatabaseProperties> dbIterator =
                MyCosmosClient.GetDatabaseQueryIterator<DatabaseProperties>();
            while (dbIterator.HasMoreResults)
            {
                foreach (DatabaseProperties dbProp in await dbIterator.ReadNextAsync())
                {
                    string DBName = dbProp.Id;
                    int countDBsInCloudAccountAsync = 0;
                    Database databaseRefObj = MyCosmosClient.GetDatabase(dbProp.Id);
                    FeedIterator<ContainerProperties> tablesIterator =
                        databaseRefObj.GetContainerQueryIterator<ContainerProperties>();
                    while (tablesIterator.HasMoreResults)
                    {
                        foreach (ContainerProperties tableProp in await tablesIterator.ReadNextAsync())
                        {
                            countDBsInCloudAccountAsync++;
                        }
                    }
                    if (countDBsInCloudAccountAsync > 3 && DBName.Length % 2 != 0)
                    {
                        dbNames.Add(dbProp.Id);
                    }
                }
            }
            if (dbNames.Count == 0)
            {
                dbNames.Add("No databases found.");
            }
            return dbNames;
        }

        private async void btn_T17_Click(object sender, EventArgs e)
        {
            if (MyCosmosClient == null)
            {
                MessageBox.Show("Cosmos Client is not created. Please create the client first.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            string userInputTableLength = textBox_T17UserInput.Text;
            if (!int.TryParse(userInputTableLength, out int tableLength))
            {
                MessageBox.Show("Please enter a valid integer for the table length.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            comboBox_T17Output.DataSource = await getTablesT17Async(userInputTableLength);
        }

        private async Task<List<string>> getTablesT17Async(string userInputTableLength)
        {
            string DBsWithTables = "";
            List<string> dbNames = new List<string>();
            FeedIterator<DatabaseProperties> dbIterator =
                MyCosmosClient.GetDatabaseQueryIterator<DatabaseProperties>();
            while (dbIterator.HasMoreResults)
            {
                foreach (DatabaseProperties dbProp in await dbIterator.ReadNextAsync())
                {
                    string DBName = dbProp.Id;
                    Database databaseRefObj = MyCosmosClient.GetDatabase(dbProp.Id);
                    FeedIterator<ContainerProperties> tablesIterator =
                        databaseRefObj.GetContainerQueryIterator<ContainerProperties>();
                    while (tablesIterator.HasMoreResults)
                    {
                        foreach (ContainerProperties tableProp in await tablesIterator.ReadNextAsync())
                        {
                            string tableName = tableProp.Id;
                            if (tableName.Length > int.Parse(userInputTableLength))
                            {
                                dbNames.Add($"{dbProp.Id}.{tableName}");
                                if (!DBsWithTables.Contains(dbProp.Id))
                                    DBsWithTables += $"{dbProp.Id},";
                            }
                        }
                    }
                }
            }
            textBox_T18Output.Text = DBsWithTables.TrimEnd(',');
            if (dbNames.Count == 0)
            {
                dbNames.Add("No tables found.");
            }
            return dbNames;
        }

        private async void btn_T19Ex1_Click(object sender, EventArgs e)
        {
            if (MyCosmosClient == null)
            {
                MessageBox.Show("Cosmos Client is not created. Please create the client first.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            string userInput = textBox_T19EX1.Text;
            if (userInput.Length == 0)
            {
                MessageBox.Show("Please enter a string to search for databases.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            comboBox_T19EX1Output.DataSource = await getDBsT19Async(userInput);
        }

        private async Task<List<string>> getDBsT19Async(string userInput)
        {
            List<string> dbNames = new List<string>();
            FeedIterator<DatabaseProperties> dbIterator =
                MyCosmosClient.GetDatabaseQueryIterator<DatabaseProperties>();
            while (dbIterator.HasMoreResults)
            {
                foreach (DatabaseProperties dbProp in await dbIterator.ReadNextAsync())
                {
                    Database databaseRefObj = MyCosmosClient.GetDatabase(dbProp.Id);
                    FeedIterator<ContainerProperties> tablesIterator =
                        databaseRefObj.GetContainerQueryIterator<ContainerProperties>();
                    while (tablesIterator.HasMoreResults)
                    {
                        foreach (ContainerProperties tableProp in await tablesIterator.ReadNextAsync())
                        {
                            if (dbProp.Id.Contains(userInput) && tableProp.Id.Contains(userInput))
                            {
                                if (!dbNames.Contains(dbProp.Id))
                                {
                                    dbNames.Add($"{dbProp.Id}");
                                }
                            }
                        }
                    }
                }
            }
            if (dbNames.Count == 0)
            {
                dbNames.Add("No tables found.");
            }
            return dbNames;
        }

        private async void btn_T19Ex2_Click(object sender, EventArgs e)
        {
            if (MyCosmosClient == null)
            {
                MessageBox.Show("Cosmos Client is not created. Please create the client first.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            string userInput = textBox_T19EX1.Text;
            if (userInput.Length == 0)
            {
                MessageBox.Show("Please enter a string to search for databases.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            List<string> dbNames = new List<string>();
            dbNames = await getDBsT19Ex2Async(userInput);
            int maxlength = 0;
            dbNames.ForEach(dbName =>
            {
                maxlength = Math.Max(maxlength, dbName.Length);
            });
            List<string> results = new List<string>();
            dbNames.ForEach(dbName =>
            {
                if (dbName.Length == maxlength)
                    results.Add(dbName);
            });
            comboBox_T19EX2Output.DataSource = results;
        }
        private async Task<List<string>> getDBsT19Ex2Async(string userInput)
        {
            List<string> dbNames = new List<string>();
            FeedIterator<DatabaseProperties> dbIterator =
                MyCosmosClient.GetDatabaseQueryIterator<DatabaseProperties>();
            while (dbIterator.HasMoreResults)
            {
                foreach (DatabaseProperties dbProp in await dbIterator.ReadNextAsync())
                {
                    Database databaseRefObj = MyCosmosClient.GetDatabase(dbProp.Id);
                    FeedIterator<ContainerProperties> tablesIterator =
                        databaseRefObj.GetContainerQueryIterator<ContainerProperties>();
                    while (tablesIterator.HasMoreResults)
                    {
                        foreach (ContainerProperties tableProp in await tablesIterator.ReadNextAsync())
                        {
                            if (dbProp.Id.Contains(userInput) && tableProp.Id.Contains(userInput))
                            {
                                if (!dbNames.Contains(dbProp.Id))
                                {
                                    dbNames.Add($"{dbProp.Id} ");
                                }
                            }
                        }
                    }
                }
            }
            if (dbNames.Count == 0)
            {
                dbNames.Add("No tables found.");
            }
            return dbNames;
        }

        private async void btn_T20_Click(object sender, EventArgs e)
        {
            if (MyCosmosClient == null)
            {
                MessageBox.Show("Cosmos Client is not created. Please create the client first.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            textBox_T20.Text = await GetDBsT20Async();
        }

        private async Task<string> GetDBsT20Async()
        {
            var dbTableCounts = new List<(string DbName, int TableCount)>();
            int maxTables = 0;
            int totalTables = 0;

            FeedIterator<DatabaseProperties> dbIterator =
                MyCosmosClient.GetDatabaseQueryIterator<DatabaseProperties>();

            while (dbIterator.HasMoreResults)
            {
                foreach (DatabaseProperties dbProp in await dbIterator.ReadNextAsync())
                {
                    int currentDbTables = 0;
                    Database databaseRefObj = MyCosmosClient.GetDatabase(dbProp.Id);

                    FeedIterator<ContainerProperties> tablesIterator =
                        databaseRefObj.GetContainerQueryIterator<ContainerProperties>();

                    while (tablesIterator.HasMoreResults)
                    {
                        foreach (ContainerProperties _ in await tablesIterator.ReadNextAsync())
                        {
                            currentDbTables++;
                        }
                    }

                    dbTableCounts.Add((dbProp.Id, currentDbTables));
                    totalTables += currentDbTables;
                    if (currentDbTables > maxTables)
                    {
                        maxTables = currentDbTables;
                    }
                }
            }

            if (dbTableCounts.Count == 0)
            {
                return "No database exists in the current cloud account";
            }

            if (totalTables == 0)
            {
                return "There are no tables in any of the databases.";
            }

            List<string> topDatabases = dbTableCounts
                .Where(x => x.TableCount == maxTables)
                .Select(x => x.DbName)
                .ToList();

            return $"The following databases contain {maxTables} tables: {string.Join(" , ", topDatabases)}";
        }

        private void groupBox15_Enter(object sender, EventArgs e)
        {

        }

        private async void btn_SaveDriverDataIntoCloud_Click(object sender, EventArgs e)
        {
            string db = textBox_DataBaseNameT25.Text;
            string container = textBox_ContainerNameT25.Text;

            if (string.IsNullOrEmpty(db) || string.IsNullOrEmpty(container))
            {
                MessageBox.Show("Please enter both database and container names.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Driver ruslan = new Driver
            {
                id = Guid.NewGuid().ToString(),
                DriverName = "Ruslan",
                YearsInService = 5,
                Age = 30,
                Passengers = new Passenger[]
                {
                    new Passenger { Name = "Alice", Age = 25, SpecialRequest = "Window seat" },
                    new Passenger { Name = "Bob", Age = 28, SpecialRequest = "No special request" }
                },
                CabStations = new CabStation[]
                {
                    new CabStation { StationAddress = "123 Main St" },
                    new CabStation { StationAddress = "456 Elm St" }
                }
            };

            await SaveDriverDataIntoCloudAsync(db, container, ruslan);
        }

        private async Task SaveDriverDataIntoCloudAsync(string db, string container, Driver ruslan)
        {
            DatabaseResponse databaseResponse = await MyCosmosClient.CreateDatabaseIfNotExistsAsync(db);
            System.Net.HttpStatusCode statusCode = databaseResponse.StatusCode;
            if (statusCode == System.Net.HttpStatusCode.Created ||
                statusCode == System.Net.HttpStatusCode.OK)
            {
                Database dbObj = databaseResponse.Database;
                ContainerResponse containerResponse = await dbObj.CreateContainerIfNotExistsAsync(container, "/id");
                System.Net.HttpStatusCode containerStatusCode = containerResponse.StatusCode;
                if (containerStatusCode == System.Net.HttpStatusCode.Created ||
                    containerStatusCode == System.Net.HttpStatusCode.OK)
                {
                    Microsoft.Azure.Cosmos.Container containerRefObj = containerResponse.Container;
                    await containerRefObj.CreateItemAsync<Driver>(ruslan);
                }
                else
                {
                    MessageBox.Show("Error creating container: " + containerStatusCode.ToString(),
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }
    }
}