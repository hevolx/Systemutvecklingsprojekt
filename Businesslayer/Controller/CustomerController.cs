
﻿using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text.RegularExpressions;
using Datalayer;
using Datalayer.Repositories;
using Datalayer.Repositories.Interfaces;
using Entities.Model;

namespace Businesslayer
{
    /// <summary>
    /// Hanterar validering och CRUD för Customers (medlemsklubben).
    /// </summary>
    public class CustomerController
    {
        private readonly IUnitOfWork _uow;

        public CustomerController()
        {
            _uow = new UnitOfWork();
        }

        // ----------------- VALIDERING -----------------

        public (bool IsValid, List<string> Errors) ValidateCustomerInput(
            string? firstName, string? lastName, string? email, string? phoneNumber)
        {
            var errors = new List<string>();

            // 1) Namn
            if (string.IsNullOrWhiteSpace(firstName) || firstName.Trim().Length < 2)
                errors.Add("Förnamn måste anges (minst 2 tecken).");

            if (string.IsNullOrWhiteSpace(lastName) || lastName.Trim().Length < 2)
                errors.Add("Efternamn måste anges (minst 2 tecken).");

            // 2) E-post (format + längd)
            if (string.IsNullOrWhiteSpace(email))
            {
                errors.Add("E-post måste anges.");
            }
            else
            {
                if (email.Length > 256) errors.Add("E-post får vara max 256 tecken.");
                var emailAttr = new EmailAddressAttribute();
                if (!emailAttr.IsValid(email))
                    errors.Add("E-post har ogiltigt format.");
            }

            // 3) Telefon (svenskt tolerant format: siffror, mellanslag, bindestreck, ev. inledande +)
            if (string.IsNullOrWhiteSpace(phoneNumber))
            {
                errors.Add("Telefonnummer måste anges.");
            }
            else
            {
                // Tillåt +, siffror, mellanslag, bindestreck; 7–20 tecken totalt
                if (!Regex.IsMatch(phoneNumber, @"^\+?[0-9 \-]{7,20}$"))
                    errors.Add("Telefonnummer har ogiltigt format.");
            }

            return (errors.Count == 0, errors);
        }

        // Ytterligare validering: dubblettkontroll på e-post
        public (bool IsUnique, string? Error) ValidateUniqueEmail(string email, int? ignoreCustomerId = null)
        {
            var repo = _uow.Customers as ICustomerRepository;

            if (repo == null) return (false, "Kundrepository är inte tillgängligt.");

            var existing = repo.GetByEmail(email);
            if (existing != null && existing.CustomerId != ignoreCustomerId)
                return (false, "Det finns redan en medlem med denna e-postadress.");

            return (true, null);
        }

        // ----------------- CRUD -----------------

        public (Customer? Created, List<string> Errors) CreateCustomer(
            string firstName, string lastName, string email, string phoneNumber, int restaurantId)
        {
            var (ok, errs) = ValidateCustomerInput(firstName, lastName, email, phoneNumber);
            if (!ok) return (null, errs);

            var (unique, err) = ValidateUniqueEmail(email);
            if (!unique) { errs.Add(err!); return (null, errs); }

            var customer = new Customer
            {
                FirstName = firstName.Trim(),
                LastName = lastName.Trim(),
                Email = email.Trim(),
                PhoneNumber = phoneNumber.Trim(),
                RestaurantId = restaurantId,
                LoyaltyLevel = Customer.Loyalty.Bronze
            };

            _uow.Customers.Add(customer);
            _uow.Save();
            return (customer, errs);
        }

        public (Customer? Updated, List<string> Errors) UpdateCustomer(
            int customerId, string firstName, string lastName, string email, string phoneNumber)
        {
            var errs = new List<string>();

            var customer = _uow.Customers.Get(customerId);
            if (customer == null) { errs.Add("Kunden hittades inte."); return (null, errs); }

            var (ok, baseErrs) = ValidateCustomerInput(firstName, lastName, email, phoneNumber);
            if (!ok) { errs.AddRange(baseErrs); return (null, errs); }

            // Om e-post ändras, kontrollera dubblett
            if (!string.Equals(customer.Email, email, StringComparison.OrdinalIgnoreCase))
            {
                var (unique, err) = ValidateUniqueEmail(email, ignoreCustomerId: customerId);
                if (!unique) { errs.Add(err!); return (null, errs); }
            }

            customer.FirstName = firstName.Trim();
            customer.LastName = lastName.Trim();
            customer.Email = email.Trim();
            customer.PhoneNumber = phoneNumber.Trim();

            // Din IRepository/UnitOfWork sparar ändringen när Save() anropas
            _uow.Save();

            return (customer, errs);
        }

        public bool DeleteCustomer(int customerId, out string? error)
        {
            error = null;
            var customer = _uow.Customers.Get(customerId);
            if (customer == null) { error = "Kunden hittades inte."; return false; }

            _uow.Customers.Remove(customer);
            _uow.Save();
            return true;
        }

        public Customer? GetCustomer(int customerId) => _uow.Customers.Get(customerId);

        // Hjälpmetod för listning per restaurang (om du vill begränsa per servitörens restaurang)
        public IEnumerable<Customer> GetCustomersForRestaurant(int restaurantId)
        {
            // Om ditt IRepository har t.ex. GetAll() kan du filtrera här.
            // Annars kan du lägga till en metod i ICustomerRepository för detta.
            // Temporärt: hämta alla och filtrera i minnet om GetAll() finns.
            // return _uow.Customers.GetAll().Where(c => c.RestaurantId == restaurantId);

            // Fallback om GetAll() inte finns i din förenklade IRepository:
            // Lägg hellre till en ny repositoriemetod vid behov.
            throw new NotImplementedException("Lägg ev. till GetAll() i IRepository eller en repo-metod för filtrerad listning.");
        }


    public class CustomerService
        {
            public List<Customer> GetAllCustomers()
            {
                using (var context = new RestoNationContext(new Microsoft.EntityFrameworkCore.DbContextOptions<RestoNationContext>()))
                {
                    var repo = new CustomerRepository(context);
                    return repo.GetAllCustomers();
                }

            }
        }
    }
}

