using Microsoft.VisualStudio.TestTools.UnitTesting;
using PatientApi.Services;
using System.Linq;

namespace PatientApi.Tests
{
    [TestClass]
    public class PatientServiceTests
    {
        private PatientService _patientService;

        [TestInitialize]
        public void Setup()
        {
            _patientService = new PatientService();
        }

        [TestMethod]
        public void SearchPatients_ByName_ReturnsCorrectPatient()
        {
            // Act
            var results = _patientService.SearchPatients("João", null).ToList();

            // Assert
            Assert.AreEqual(1, results.Count);
            Assert.AreEqual("João Silva", results[0].Name);
        }

        [TestMethod]
        public void SearchPatients_ByGender_ReturnsCorrectPatients()
        {
            // Act
            var results = _patientService.SearchPatients(null, "Masculino").ToList();

            // Assert
            Assert.AreEqual(2, results.Count);
            Assert.IsTrue(results.All(p => p.Gender == "Masculino"));
        }

        [TestMethod]
        public void GetPatientPhones_ValidId_ReturnsPhones()
        {
            // Act
            var phones = _patientService.GetPatientPhones(1).ToList();

            // Assert
            Assert.AreEqual(2, phones.Count);
            Assert.AreEqual("(11) 98888-7777", phones[0]);
        }

        [TestMethod]
        public void GetPatientPhones_InvalidId_ReturnsEmptyList()
        {
            // Act
            var phones = _patientService.GetPatientPhones(99).ToList();

            // Assert
            Assert.AreEqual(0, phones.Count);
        }
    }
}
