using WebApplication4.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace WebApplication4.Repository
{
    public class VisitRepository
    {
        string _connectionString;
        public VisitRepository(DatabaseConfig dbconfig)
        {
            _connectionString = dbconfig.ConnectionString;
        }


        public async Task<bool> CreateVisitAsync(Visit visit)
        {
            try
            {
                using SqlConnection connect = new(_connectionString);
                string query = @"exec sp_InsertVisit @DoctorId, @PatientId,@AppointmentID, @DiagnosisSummary, @Prescriptions, @Symptoms, 
                             @VisitType, @VisitDateTime, @CreatedAt, @FollowUpDate";
                using SqlCommand command = new(query, connect);
                command.Parameters.AddWithValue("@VisitId", visit.VisitId);
                command.Parameters.AddWithValue("@DoctorId", visit.DoctorId);
                command.Parameters.AddWithValue("@PatientId", visit.PatientId);
                command.Parameters.AddWithValue("@AppointmentID", visit.AppointmentId);
                command.Parameters.AddWithValue("@DiagnosisSummary", visit.DiagnosisSummary);
                command.Parameters.AddWithValue("@Prescriptions", visit.Prescriptions);
                command.Parameters.AddWithValue("@Symptoms", visit.Symptoms);
                command.Parameters.AddWithValue("@VisitType", visit.VisitType);
                command.Parameters.AddWithValue("@VisitDateTime", visit.VisitDateTime);
                command.Parameters.AddWithValue("@CreatedAt", visit.CreatedAt);
                command.Parameters.AddWithValue("@FollowUpDate", (object?)visit.FollowUpDate ?? DBNull.Value);
                await connect.OpenAsync();
                using SqlDataReader reader = await command.ExecuteReaderAsync();
                if(await reader.ReadAsync())
                {
                    bool result=reader.GetInt32(reader.GetOrdinal("Success"))==1;
                    string message=reader.GetString(reader.GetOrdinal("Message"));
                    int visitId=reader.GetInt32(reader.GetOrdinal("VisitId"));
                    if (result)
                    {
                        Console.WriteLine($"Visit created successfully with VisitId: {visitId}");
                        return true;
                    }
                    else
                    {
                        Console.WriteLine("Error creating Visit: " + message);
                        return false;
                    }
                }
                else
                {
                    Debug.WriteLine("Failed to create Visit");
                    return false;
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Exception: " + e.Message);
                return false;
            }
        }
        public async Task<int> GetLastVisitAsync()
        {
            try
            {
                using SqlConnection connect = new(_connectionString);
                await connect.OpenAsync();
                string query = $"select top 1 VisitId from Visit order by VisitID Desc";
                using SqlCommand command = new(query, connect);
                using SqlDataReader reader = await command.ExecuteReaderAsync();
                if (await reader.ReadAsync())
                {
                    Debug.WriteLine(reader.GetInt32(0));
                    return reader.GetInt32(0);
                }
                else
                {
                    return 6001;
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                return 0;
            }
        }
    }
}
