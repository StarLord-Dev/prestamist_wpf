using Microsoft.EntityFrameworkCore;
using prestamist.data.models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace prestamist.data.repository
{
    public class ClientRepository
    {

        private readonly AppDbContext context = new AppDbContext();

        public List<models.Client> GetAll() => context.Clients.ToList();

        public models.Client? GetById(int id) => context.Clients.Find(id);

        public bool Add(string name, string document, string phone, string? email, string? address)
        {
            try
            {
                context.Clients.Add(new models.Client
                {
                    Name = name,
                    Document = document,
                    Phone = phone,
                    Email = email,
                    Address = address
                });
                context.SaveChanges();
                return true;
            } catch(Exception ex)
            {
               // MessageBox.Show("Ocurrió un error al agregar el cliente: " + ex.Message + ex.StackTrace + ex.InnerException, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
        }

        public void Update(models.Client client)
        {
            context.Clients.Update(client);
            context.SaveChanges();
        }

        public async Task<List<Client>> searchClientsByDocumentOrNameAsync(string input)
        {
            

            if (string.IsNullOrEmpty(input)) return new List<Client>();

            input = input.Trim();
            using var _context = new AppDbContext();

            return await _context.Clients
                .AsNoTracking()
                .Where(c =>
                    c.Document.Contains(input) ||
                    EF.Functions.Like(c.Name, $"{input}%")
                )
                .OrderBy(c => c.Name)
                .Take(10)
                .ToListAsync();

        }
    }

}

