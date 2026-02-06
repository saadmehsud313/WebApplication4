using WebApplication4.Repositories;
using WebApplication4.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebApplication4.Services
{
    public class DoctorService
    {
        private readonly DoctorRepository _doctorRepository;
        public DoctorService(DoctorRepository doctorRepository) 
        {
            _doctorRepository = doctorRepository;
        }
        public List<Doctor> GetAllDoctors()
        {
            return _doctorRepository.GetAllDOctors();
        }
        public async Task<int> GetDocIDByStaffId(int staffId)
        {
            return await _doctorRepository.GetDocIDByStaffId(staffId);
        }
        public async Task<Doctor> GetDoctorByIDAsync(int doctorId)
        {
            return await _doctorRepository.GetDoctorByIDAsync(doctorId);
        }
    }
}
