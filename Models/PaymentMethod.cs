using System;
using System.Collections.Generic;
using System.Text;

namespace Lecture14.Models
{
    internal abstract class PaymentMethod
    {

        public abstract void ProcessPayment(decimal amount); /// შვილისთვის სავალდებულოად გადაწერა
	}
}