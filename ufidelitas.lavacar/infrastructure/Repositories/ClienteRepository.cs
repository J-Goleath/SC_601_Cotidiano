using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Web;
using ufidelitas.lavacar.infrastructure.DbContexts;
using ufidelitas.lavacar.Models;

namespace ufidelitas.lavacar.infrastructure.Repositories
{
    public class ClienteRepository : Repository<Cliente>, IClienteRepostory
    {
        public ClienteRepository(LavacarContext context) : base(context) { }
    }
}