using System;
using System.Collections.Generic;
using System.Linq;
using PatientApi.Models;

namespace PatientApi.Services
{
    public interface IPatientService
    {
        IEnumerable<Patient> SearchPatients(string name, string gender);
        IEnumerable<string> GetPatientPhones(int patientId);
    }

    public class PatientService : IPatientService
    {
        private readonly List<Patient> _patients;

        public PatientService()
        {
            _patients = new List<Patient>
            {
                new Patient 
                { 
                    Id = 1, 
                    Name = "João Silva", 
                    Age = 30, 
                    BirthDate = new DateTime(1994, 5, 10), 
                    Gender = "Masculino",
                    Phones = new List<string> { "(11) 98888-7777", "(11) 3333-4444" }
                },
                new Patient 
                { 
                    Id = 2, 
                    Name = "Maria Oliveira", 
                    Age = 25, 
                    BirthDate = new DateTime(1999, 8, 20), 
                    Gender = "Feminino",
                    Phones = new List<string> { "(21) 97777-6666", "(21) 2222-3333", "(21) 91111-2222" }
                },
                new Patient 
                { 
                    Id = 3, 
                    Name = "Carlos Souza", 
                    Age = 45, 
                    BirthDate = new DateTime(1979, 3, 15), 
                    Gender = "Masculino",
                    Phones = new List<string> { "(31) 96666-5555" }
                }
            };
        }

        public IEnumerable<Patient> SearchPatients(string name, string gender)
        {
            var query = _patients.AsEnumerable();

            if (!string.IsNullOrEmpty(name))
            {
                query = query.Where(p => p.Name.Contains(name, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrEmpty(gender))
            {
                query = query.Where(p => p.Gender.Equals(gender, StringComparison.OrdinalIgnoreCase));
            }

            return query.ToList();
        }

        public IEnumerable<string> GetPatientPhones(int patientId)
        {
            var patient = _patients.FirstOrDefault(p => p.Id == patientId);
            return patient?.Phones ?? new List<string>();
        }
    }
}
