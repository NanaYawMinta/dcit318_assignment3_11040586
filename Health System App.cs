using System;
using System.Collections.Generic;
using System.Linq;

namespace HealthSystemApp
{
    // a) Generic repository
    public class Repository<T>
    {
        private readonly List<T> items = new();
        public void Add(T item) => items.Add(item);
        public List<T> GetAll() => new(items);
        public T? GetById(Func<T, bool> predicate) => items.FirstOrDefault(predicate);
        public bool Remove(Func<T, bool> predicate)
        {
            var item = items.FirstOrDefault(predicate);
            if (item is null) return false;
            return items.Remove(item);
        }
    }

    // b) Patient
    public class Patient
    {
        public int Id;
        public string Name;
        public int Age;
        public string Gender;

        public Patient(int id, string name, int age, string gender)
        {
            Id = id; Name = name; Age = age; Gender = gender;
        }

        public override string ToString() => $"Patient(Id={Id}, Name={Name}, Age={Age}, Gender={Gender})";
    }

    // c) Prescription
    public class Prescription
    {
        public int Id;
        public int PatientId;
        public string MedicationName;
        public DateTime DateIssued;

        public Prescription(int id, int patientId, string medicationName, DateTime dateIssued)
        {
            Id = id; PatientId = patientId; MedicationName = medicationName; DateIssued = dateIssued;
        }

        public override string ToString() => $"Prescription(Id={Id}, PatientId={PatientId}, Med={MedicationName}, Date={DateIssued:d})";
    }

    public class Program
    {
        private readonly Repository<Patient> _patientRepo = new();
        private readonly Repository<Prescription> _prescriptionRepo = new();
        private Dictionary<int, List<Prescription>> _prescriptionMap = new();

        public void SeedData()
        {
            _patientRepo.Add(new Patient(1, "Alice Smith", 28, "Female"));
            _patientRepo.Add(new Patient(2, "Bob Johnson", 40, "Male"));
            _patientRepo.Add(new Patient(3, "Clara Mensah", 33, "Female"));

            _prescriptionRepo.Add(new Prescription(100, 1, "Amoxicillin 500mg", DateTime.Today.AddDays(-10)));
            _prescriptionRepo.Add(new Prescription(101, 2, "Ibuprofen 200mg", DateTime.Today.AddDays(-5)));
            _prescriptionRepo.Add(new Prescription(102, 1, "Cetirizine 10mg", DateTime.Today.AddDays(-2)));
            _prescriptionRepo.Add(new Prescription(103, 3, "Metformin 500mg", DateTime.Today.AddDays(-1)));
            _prescriptionRepo.Add(new Prescription(104, 2, "Paracetamol 1g", DateTime.Today));
        }

        public void BuildPrescriptionMap()
        {
            _prescriptionMap = _prescriptionRepo.GetAll()
                .GroupBy(p => p.PatientId)
                .ToDictionary(g => g.Key, g => g.ToList());
        }

        public void PrintAllPatients()
        {
            Console.WriteLine("=== Patients ===");
            foreach (var p in _patientRepo.GetAll())
                Console.WriteLine(p);
        }

        public List<Prescription> GetPrescriptionsByPatientId(int patientId)
        {
            return _prescriptionMap.TryGetValue(patientId, out var list) ? list : new List<Prescription>();
        }

        public void PrintPrescriptionsForPatient(int id)
        {
            Console.WriteLine($"\n=== Prescriptions for PatientId={id} ===");
            var list = GetPrescriptionsByPatientId(id);
            if (list.Count == 0)
            {
                Console.WriteLine("No prescriptions found.");
                return;
            }
            foreach (var pr in list) Console.WriteLine(pr);
        }

        public static void Main()
        {
            var app = new Program();
            app.SeedData();
            app.BuildPrescriptionMap();
            app.PrintAllPatients();

            // Choose a patient to display prescriptions for (e.g., 2)
            app.PrintPrescriptionsForPatient(2);
        }
    }
}
