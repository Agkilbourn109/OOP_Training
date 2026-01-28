using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Training
{
    public class SavingsAccount : BankAccount  //savings account adopts from BankAccount all propierties
    {
        public decimal InterestRate { get; set; }//each class should initialize and costruct
                                                 //its own propierties, BankAccount constructions in 
                                                 //BankAccount run seperately from InterestRate
                                                 //class but inherite triats from BankAccount

        public SavingsAccount(string owner, decimal interestRate):base(owner + " Savings" + " ("+interestRate+"%)")     
            
        //Constructor required for inheritance to take place
        {
            InterestRate = interestRate;
        }
    }
}
