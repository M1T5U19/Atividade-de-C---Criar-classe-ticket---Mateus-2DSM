using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VendaIngressosCinema.Models
{
    public class People
    {
        //Metódo construtor
        public People(string name, string email, string document, string password, string birthday)
        {
            this.id = 1;
            setName(name);
            setEmail(email);
            setDocument(document);
            setPassword(password);
            setBirthday(birthday);


        }


        //atributos
        private int id;
        private string name;
        private string email;
        private string document;
        private string password;
        private string birthday;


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

       
        public string getEmail()
        {
            return email;
        }

        public void setEmail(string email)
        {
            this.email = email;
        }


        
        public string getDocument()
        {
            return document;
        }

        public void setDocument(string document)
        {
            this.document = document;
        }



        
        public string getPassword()
        {
            return password;
        }
        public void setPassword(string password)
        {
            this.password = password;
        }



        
        public string getBirthday()
        {
            return birthday;
        }

        public void setBirthday(string birthday)
        {
            this.birthday = birthday;
        }
    }
}