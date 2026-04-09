using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VendaIngressosCinema.Models
{
    public class Ticket
    {
        //Método construtor
        public Ticket(string name, string price, string description, string dateTime, string location, string indication)
        {
            this.id = 1;
            setName(name);
            setPrice(price);
            setDescription(description);
            setDatetime(dateTime);
            setLocation(location);
            setIndication(indication);


        }

        //atributos
        private int id;
        private string name;
        private string price;
        private string description;
        private string dateTime;
        private string location;
        private string indication;


        //get e set

        public int getId()
        {
            return id;
        }

        public void setId(int id)
        {
            this.id = id;
        }




        public string getName()
        {
            return name;
        }

        public void setName(string name)
        {
            this.name = name;
        }



        public string getPrice()
        {
            return price;
        }
        public void setPrice(string price)
        {
            this.price = price;
        }

        public string getDescription()
        {
            return description;
        }
        public void setDescription(string description)
        {
            this.description = description;
        }



        public string getDatetime()
        {
            return dateTime;
        }
        public void setDatetime(string dateTime)
        {
            this.dateTime = dateTime; 
        }


        public string getLocation()
        {
            return location;
        }
        public void setLocation(string location)
        {
            this.location = location;
        }
        public string getIndication()
        {
            return indication;
        }
        public void setIndication(string indication)
        {
            this.indication = indication;
        }
    } 
}
