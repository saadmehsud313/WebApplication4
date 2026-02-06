using WebApplication4.Repository;
using WebApplication4.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;

namespace WebApplication4.Services
{
    public class PatientService
    {
        private readonly PatientRepository _patientRepository;
        public PatientService(PatientRepository patientRepository)
        {
            _patientRepository = patientRepository;
        }
        
        public async Task<bool> AddPatient(Patient patient)
        {     
            patient.PatientId = await _patientRepository.GetLastPatientAsync()+1;
            return await _patientRepository.AddPatientAsync(patient);
        }
        public async Task<Patient> GetPatient(int patientId)
        {
            return await _patientRepository.GetPatientAsync(patientId);
        }
        
    }
}
