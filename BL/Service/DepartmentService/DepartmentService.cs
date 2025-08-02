using BL.Dto;
using BL.Repository;
using DAL.Data;
using DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Service.DepartmentService
{
    public  class DepartmentService: IDepartmentService
    {
        private readonly Repository<Department> _DepartmentRepo;
        public DepartmentService(Repository<Department> DepartmentRepo)
        {
            _DepartmentRepo = DepartmentRepo;
        }

        
        public  List<DepartmentDto> GetAll()
        {       
            var result =  new List <DepartmentDto>();
           var departments= _DepartmentRepo.GetAll();
            foreach (var department in departments)
            {
                result.Add(new DepartmentDto(department));
            }
            return result;
        }

        public DepartmentDto GetById(int id)
        {
            return new DepartmentDto(_DepartmentRepo.GetById(id));
        }
        public DepartmentDto Add(DepartmentDto dto)
        {
            var department = dto.ConvertToModel(dto);
            try
            {

                //CheckName(dto);
                    _DepartmentRepo.Add(department);
                    
               

            }
            catch (Exception e)
            {
                throw new ArgumentOutOfRangeException("Cant add department", e);
            }
            return new DepartmentDto(department);
        }
        public DepartmentDto Update(DepartmentDto dto)
        {
            var oldDepartment = _DepartmentRepo.GetById(dto.Id);
            if (oldDepartment != null)
            {

                try
                {
                    oldDepartment.Name = dto.Name;
                    oldDepartment.Description = dto.Description;
                    _DepartmentRepo.Update(oldDepartment);

                }
                catch (Exception e)
                {
                    throw new ArgumentOutOfRangeException($"Cant update department name {dto.Name}", e);
                }
            }
            return new DepartmentDto(oldDepartment);
        }
        public bool Delete(int id)
        {
           return _DepartmentRepo.Delete(id);
        }

        public bool CheckDatabase(DepartmentDto model)
        {
            throw new NotImplementedException();
        }
        private bool CheckName(DepartmentDto model)
        {
            return true;
        }
    }
}
