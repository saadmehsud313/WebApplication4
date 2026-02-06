using WebApplication4.Models;
using WebApplication4.Repository;
using System;
using System.Collections.Generic;
using System.Text;

namespace WebApplication4.Services
{
    public class VisitService
    {
        private readonly VisitRepository _visitRepository;
        private readonly DoctorService _doctorService;
        public VisitService(VisitRepository visitRepository, DoctorService doctorService)
        {
            _visitRepository = visitRepository;
            _doctorService = doctorService;
        }
        public async Task<bool> CreateVisit(Visit visit)
        {
            int id =await _doctorService.GetDocIDByStaffId(visit.DoctorId);
            visit.DoctorId = id;
            return await _visitRepository.CreateVisitAsync(visit);
        }
    }
}
