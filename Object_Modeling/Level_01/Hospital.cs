    public class Hospital
    {
        public string Name;
        public List<Doctor> Doctors = new List<Doctor>();
        public List<Patient> Patients = new List<Patient>();
        public Hospital(string name)
        {
            Name = name;
        }
        public void AddDoctor(Doctor doctor)
        {
            Doctors.Add(doctor);
        }

        public void AddPatient(Patient patient)
        {
            Patients.Add(patient);
        }

    }

    public class Doctor
    {
        public string Name;
        public List<Patient> Patients = new List<Patient>();

        public Doctor(string name)
        {
            Name = name;
        }

        public void AddPatient(Patient patient)
        {
            Patients.Add(patient);
            patient.Doctors.Add(this);
        }

        public void Consult(Patient patient)
        {
            Console.WriteLine($"Doctor {Name} is consulting with Patient {patient.Name}.");
        }

        public void ShowPatients()
        {
            Console.WriteLine($"Doctor {Name} has the following patients:");
            foreach (var patient in Patients)
            {
                Console.WriteLine($"- {patient.Name}");
            }
        }
    }

    public class Patient
    {
        public string Name;
        public List<Doctor> Doctors = new List<Doctor>();
        public Patient(string name)
        {
            Name = name;
        }

        public void ShowDoctors()
        {
            Console.WriteLine($"Patient {Name} has consulted with the following doctors:");
            foreach (var doctor in Doctors)
            {
                Console.WriteLine($"- Dr. {doctor.Name}");
            }
        }
    }