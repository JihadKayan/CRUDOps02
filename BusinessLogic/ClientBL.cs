using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BusinessModels;
using DataAccess;

namespace BusinessLogic
{
    public class ClientBL
    {
        public MessageModel AddUpdateEmployee(Client client)
        {
            var uptClient = new DbContext(null);

            return uptClient.AddUpdateClients(client);
        }

        public List<Client> GetAllClients()
        {
            var dbContext = new DbContext(null);
            return dbContext.GetAllClients();
        }

        public Client GetClientById(int id)
        {
            var dbContext = new DbContext(null);
            return dbContext.GetClientById(id);
        }
        public MessageModel DeleteClient(int id)
        {
            var dbContext = new DbContext(null);
            return dbContext.deleteClientById(id);
        }

    }
}
