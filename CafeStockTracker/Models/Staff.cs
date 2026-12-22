using System;

namespace CafeStockTracker.Models
{
    /// <summary>
    /// Base class of every staff member. It is abstract: nobody is "just a Staff",
    /// every user is either a Manager or a Cashier. The screens ask the object what it
    /// may do (polymorphism) instead of checking role strings everywhere.
    /// </summary>
    public abstract class Staff
    {
        public int Id { get; }
        public string Username { get; }
        public string FullName { get; }

        protected Staff(int id, string username, string fullName)
        {
            Id = id;
            Username = username;
            FullName = fullName;
        }

        /// <summary>Role name, also the value stored in Staff.Role.</summary>
        public abstract string RoleName { get; }

        /// <summary>May open the product and recipe screen.</summary>
        public abstract bool CanManageProducts { get; }

        /// <summary>May open the raw material stock screen.</summary>
        public abstract bool CanManageStock { get; }

        /// <summary>May open the report screen.</summary>
        public abstract bool CanViewReports { get; }

        /// <summary>Every user may sell; a subclass could override this.</summary>
        public virtual bool CanSell => true;

        public override string ToString() => $"{FullName} ({RoleName})";

        /// <summary>
        /// Factory: turns the Role column of a database row into the right subclass.
        /// </summary>
        public static Staff Create(int id, string username, string fullName, string role)
        {
            switch (role)
            {
                case Manager.Role: return new Manager(id, username, fullName);
                case Cashier.Role: return new Cashier(id, username, fullName);
                default: throw new ArgumentException("Unknown role: " + role);
            }
        }
    }

    /// <summary>Manager: full access to every screen.</summary>
    public class Manager : Staff
    {
        public const string Role = "Manager";

        public Manager(int id, string username, string fullName)
            : base(id, username, fullName) { }

        public override string RoleName => "Manager";
        public override bool CanManageProducts => true;
        public override bool CanManageStock => true;
        public override bool CanViewReports => true;
    }

    /// <summary>Cashier: only the sales screen.</summary>
    public class Cashier : Staff
    {
        public const string Role = "Cashier";

        public Cashier(int id, string username, string fullName)
            : base(id, username, fullName) { }

        public override string RoleName => "Cashier";
        public override bool CanManageProducts => false;
        public override bool CanManageStock => false;
        public override bool CanViewReports => false;
    }
}
