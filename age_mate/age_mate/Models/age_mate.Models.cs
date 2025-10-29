using System;
namespace age_mate.Models
{
    public class AgeDetails
    {
        private int _age1; private int _age2; private int _totalAge;
        // Constructor to initialize ages
        public AgeDetails(int age1, int age2)
        {
            _age1 = age1;
            _age2 = age2;
            CalculateTotalAge();
        }

        // Getters and setters for age1
        public int Age1
        {
            get { return _age1; }
            set { _age1 = value; }
        }

        // Getters and setters for age2
        public int Age2
        {
            get { return _age2; }
            set { _age2 = value; }
        }

        // Getter and setter for total age
        public int TotalAge
        {
            get { return _totalAge; }
            set { _totalAge = value; }
        }

        // Method to calculate the total age
        public void CalculateTotalAge()
        {
            _totalAge = _age1 + _age2;
        }
    }

}
