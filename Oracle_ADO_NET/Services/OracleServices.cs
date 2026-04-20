using Dapper;
using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;
using Oracle_ADO_NET.Models;
using System.Data;

namespace Oracle_ADO_NET.Services
{
    /// <summary>
    /// Oracle Services class
    /// </summary>

    public class OracleServices : IOracleServices
    {
        private readonly IConfiguration _configuration;
        private string _connectionString;

        public OracleServices(IConfiguration configuration)
        {
            _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));

            _connectionString = _configuration.GetConnectionString("OracleDb")
                ?? throw new InvalidOperationException("Connection string 'OracleDb' is not configured.");
        }


        /// <summary>
        /// Get all branches using ADO.NET (connected later)
        /// </summary>

        public async Task<IEnumerable<Branch>> GetAllBranches()
        {
            var branches = new List<Branch>();

            const string sql = "SELECT branchNo, street, city, postcode FROM Branch";

            try
            {
                await using var connection = new OracleConnection(_connectionString); // 'await using' will close connection on completion
                await connection.OpenAsync();           // Open the connection

                await using var command = new OracleCommand(sql, connection)        // 'await using' will close the command on completion
                {
                    CommandType = CommandType.Text
                };

                await using var reader = await command.ExecuteReaderAsync();        // Send SQL statement to database and get back a reader
                                                                                    // 'await using' will close the reader on completion

                while (await reader.ReadAsync())        // DataReader in Connected layer of ADO.NET
                {
                    var branch = new Branch
                    {
                        BranchNo = reader["branchNo"]?.ToString() ?? string.Empty,
                        Street = reader["street"]?.ToString() ?? string.Empty,
                        City = reader["city"]?.ToString() ?? string.Empty,
                        Postcode = reader["postcode"]?.ToString() ?? string.Empty
                    };

                    branches.Add(branch);
                }

                return branches;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException(ex.Message);
            }
        }


        /// <summary>
        /// Get all branches using ADO.NET (disconnected later)
        /// </summary>

        public async Task<IEnumerable<Branch>> GetAllBranchesDisconnected()
        {
            const string sql = "SELECT branchNo, street, city, postcode FROM Branch";

            try
            {
                var branches = new List<Branch>();

                await using var connection = new OracleConnection(_connectionString);
                await connection.OpenAsync();

                using var command = new OracleCommand(sql, connection)
                {
                    CommandType = CommandType.Text
                };

                // Create the ADO.NET DataAdapter object and associate it with the command
                using var adapter = new OracleDataAdapter(command);

                // Create an empty in-memory table
                var table = new DataTable();

                // Execute the SQL command, retrieve the result set, and fill the DataTable
                adapter.Fill(table);

                // Loop over the rows in the result set and set up the branch objects
                foreach (DataRow row in table.Rows)
                {
                    var branch = new Branch
                    {
                        BranchNo = row["branchNo"]?.ToString() ?? string.Empty,
                        Street = row["street"]?.ToString() ?? string.Empty,
                        City = row["city"]?.ToString() ?? string.Empty,
                        Postcode = row["postcode"]?.ToString() ?? string.Empty
                    };

                    branches.Add(branch);
                }

                return branches;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException(ex.Message);
            }
        }


        /// <summary>
        /// Get all branches using ADO.NET (connected layer) using the Micro-ORM Dapper
        /// </summary>

        public async Task<IEnumerable<Branch>> GetAllBranchesDapper()
        {
            const string sql = "SELECT branchNo, street, city, postcode FROM Branch";

            try
            {
                await using var connection = new OracleConnection(_connectionString);
                await connection.OpenAsync();

                // Execute the SQL query and map the returned rows to a sequence of Branch objects.
                var branches = await connection.QueryAsync<Branch>(sql);
                return branches;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException(ex.Message);
            }
        }


        /// <summary>
        /// Get all properties managed by a given staffNo using ADO.NET using a stored procedure with JSON as the return type
        /// </summary>
        /// <param name="staffNo">staffNo to filter on</param>

        public async Task<string> GetPropertiesByStaffNoJson(string staffNo)
        {
            try
            {
                await using var connection = new OracleConnection(_connectionString);
                await connection.OpenAsync();

                await using var command = new OracleCommand("GetPropertiesByStaffNo_JSON", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                command.Parameters.Add("p_staffNo", OracleDbType.Varchar2).Value = staffNo;

                var jsonParam = new OracleParameter("p_json", OracleDbType.Clob)
                {
                    Direction = ParameterDirection.Output
                };
                command.Parameters.Add(jsonParam);

                await command.ExecuteNonQueryAsync();

                string json;

                if (jsonParam.Value == null || jsonParam.Value == DBNull.Value)
                {
                    json = "[]";
                }
                else
                {
                    var clob = (OracleClob)jsonParam.Value;

                    if (clob.IsNull)
                    {
                        json = "[]";
                    }
                    else
                    {
                        json = clob.Value;
                    }
                }

                return json;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException(ex.Message);
            }
        }


        /// <summary>
        /// Get all properties managed by a given staffNo using ADO.NET using a stored procedure using SYS_REFCURSOR as the return type
        /// </summary>
        /// <param name="staffNo">staffNo to filter on</param>
        /// 

        public async Task<IEnumerable<PropertyForRent>> GetPropertiesByStaffNoRefCursor(string staffNo)
        {
            var properties = new List<PropertyForRent>();

            try
            {
                await using var connection = new OracleConnection(_connectionString);
                await connection.OpenAsync();

                await using var command = new OracleCommand("GetPropertiesByStaffNo", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                command.Parameters.Add("p_staffNo", OracleDbType.Varchar2).Value = staffNo;

                command.Parameters.Add("c_properties", OracleDbType.RefCursor, ParameterDirection.Output);

                await using var reader = await command.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    properties.Add(new PropertyForRent
                    {
                        PropertyNo = reader["propertyNo"]?.ToString()?.Trim() ?? string.Empty,
                        Street = reader["street"]?.ToString()?.Trim() ?? string.Empty,
                        City = reader["city"]?.ToString()?.Trim() ?? string.Empty,
                        Postcode = reader["postcode"]?.ToString()?.Trim() ?? string.Empty
                    });
                }

                return properties;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException(ex.Message);
            }
        }


        /// <summary>
        /// Get count of properties managed by a given staffNo using ADO.NET using a function
        /// </summary>
        /// <param name="staffNo">staffNo to filter on</param>

        public async Task<int> GetPropertyCountForStaff(string staffNo)
        {
            try
            {
                await using var connection = new OracleConnection(_connectionString);
                await connection.OpenAsync();

                await using var command = new OracleCommand("FNGetPropertyCountForStaff", connection)
                {
                    CommandType = CommandType.StoredProcedure
                };

                var returnParam = new OracleParameter
                {
                    OracleDbType = OracleDbType.Int32,
                    Direction = ParameterDirection.ReturnValue
                };
                command.Parameters.Add(returnParam);

                command.Parameters.Add("pStaffNo", OracleDbType.Varchar2).Value = staffNo;

                await command.ExecuteNonQueryAsync();

                int count;

                // Note, although the function returns an INTEGER, in Oracle INTEGER is really a subtype of the general NUMBER type, not a completely separate storage type.
                // The Oracle provider therefore commonly returns it to .NET as OracleDecimal, which is its general numeric wrapper.
                // So we need to convert the decimal to an integer.
                if (returnParam.Value == DBNull.Value || returnParam.Value is null)
                {
                    count = 0;
                }
                else
                {
                    var oracleDecimal = (OracleDecimal)returnParam.Value;
                    count = oracleDecimal.ToInt32();
                }

                return count;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException(ex.Message);
            }

        }

    }
}
