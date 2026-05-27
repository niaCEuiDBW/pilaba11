using System;

namespace pilaba11
{
    [Serializable] 
    public class Train
    {
        public string Destination { get; set; } 
        public int TrainNumber { get; set; }  
        public string DepartureTime { get; set; }


        public Train() { }

        public Train(string destination, int trainNumber, string departureTime)
        {
            Destination = destination;
            TrainNumber = trainNumber;
            DepartureTime = departureTime;
        }
    }
}