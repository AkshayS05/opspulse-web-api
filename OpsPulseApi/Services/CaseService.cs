using Microsoft.Data.SqlClient;
using OpsPulseApi.Models;
using System.ComponentModel;

namespace OpsPulseApi.Services
{
    public class CaseService
    {
        private readonly IConfiguration _config;

        public CaseService(IConfiguration config)
        {
            _config = config;
        }

        public string GetConnectionString()

        {//create the connection with the connection string
            var connectionString = _config.GetConnectionString("ShipCore");
            return connectionString;
        }
        public async Task<List<Case>> GetCasesAsync(string? status)
        {

            var result = new List<Case>();
            //get connection with the connection string
            var connectionString = GetConnectionString();
            // establish the connection 
            using(var connection = new SqlConnection(connectionString))
            {
                var query = "SELECT case_id, status, station, shipper, case_notes, assigned_to, created_on, resolved_on, sla_deadline FROM cases";
                if (!string.IsNullOrWhiteSpace(status))
                {
                    query += " WHERE status = @status";
                }

                using (var command = new SqlCommand(query, connection))
                {
                    await connection.OpenAsync();
                    if (!string.IsNullOrWhiteSpace(status))
                    {
                        command.Parameters.AddWithValue("@status", status);
                    }

                    //get the result
                    using (var reader = await command.ExecuteReaderAsync()) { 
                        
                        while(await reader.ReadAsync())
                        {
                            result.Add(new Case
                            {
                                CaseId = (int)reader["case_id"],
                                Status = reader["status"].ToString(),
                                Shipper = reader["shipper"].ToString(),
                                Station = reader["station"].ToString(),
                                CaseNotes = reader["case_notes"].ToString(),
                                Agent = reader["assigned_to"].ToString(),
                                CreatedOn = reader["created_on"] as DateTime?,
                                ResolvedAt = reader["resolved_on"] as DateTime?,
                                SlaDeadline = reader["sla_deadline"] as DateTime?,
                            });
                        }

                    }
                }
            }
            return result;

        }
        public async Task<Case?> GetCaseByIdAsync(int id)
        {
            Case? result = null;
            //get connection with the connection string
            var connectionString = GetConnectionString();
            //make a connection with a connection string
            using(var connection = new SqlConnection(connectionString))
            {
                await connection.OpenAsync();
                //write the query
                var query = "SELECT case_id, status, shipper, station FROM cases WHERE case_id = @id ";
                
               using(var command =new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@id", id);
                    //get the reader
                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            result = new Case
                            {
                                CaseId = (int)reader["case_id"],
                                Status = reader["status"].ToString(),
                                Station = reader["station"].ToString(),
                                Shipper = reader["shipper"].ToString()
                            };

                        }
                    }
                }
            }
            return result;

        }


    }
}
