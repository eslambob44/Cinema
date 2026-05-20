using CinamaDataAccessLayer.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CinamaDataAccessLayer.Data
{

    public class CustomerRefreshToken
    {
        public long id { get; set; }
        public string Token { get; set; }
        public DateTime ExpirationDate { get; set; }
        public int CustomerID { get; set; }
        public bool IsActive { get; set; }
    }
    public class CustomerRefreshTokenData
    {
        private readonly ApplicationDbContext _context;

        public CustomerRefreshTokenData(ApplicationDbContext context)
        {
            this._context = context;
        }


        async public Task<IdentityResult> AddRefreshTokenToCustomer(Customer customer, string token , DateOnly ExpirationDate)
        {
            if (customer == null) return IdentityResult.Failed(new IdentityError { Description = "customer is null"});

            if (ExpirationDate.CompareTo(DateOnly.FromDateTime(DateTime.Now)) == -1)
                return IdentityResult.Failed(new IdentityError
                {
                    Description = "expiration date can't be in the past"
                });

            var Token = await _context.CustomerRefreshTokens.AsNoTracking()
                .Where(c=>c.CustomerID==customer.CustomerID).Select(c=>c.Token).FirstOrDefaultAsync();
            if (Token != null)
            {
                return await UpdateRefreshToken(customer,token, ExpirationDate, Token);
            }
            else
            {
                return await CreateCustomerRefreshToken(customer, token,ExpirationDate);
                
            }
        }
        async private Task<IdentityResult> CreateCustomerRefreshToken(Customer customer ,string token, DateOnly ExpirationDate)
        {
            using (var Transaction = _context.Database.BeginTransaction())
            {
                try
                {
                    RefreshToken refreshToken = new RefreshToken()
                    {
                        ExpirationDate = ExpirationDate,
                        IsActive = true,
                        Token = token
                    };

                    Models.CustomerRefreshToken customerRefreshToken = new Models.CustomerRefreshToken()
                    {
                        CustomerID = customer.CustomerID,
                        TokenId = refreshToken.Id,
                        Token = refreshToken
                    };
                    _context.CustomerRefreshTokens.Add(customerRefreshToken);
                    var Result = await _context.SaveChangesAsync();
                    if (Result == 0)
                    {
                        await Transaction.RollbackAsync();
                        return IdentityResult.Failed(new IdentityError
                        {
                            Description = "can't add token"
                        });
                    }
                    await Transaction.CommitAsync();
                    return IdentityResult.Success;
                }
                catch
                {
                    await Transaction.RollbackAsync();
                    return IdentityResult.Failed(new IdentityError
                    {
                        Description = "Can't add token"
                    });
                }
            }
        }
        async private Task<IdentityResult> UpdateRefreshToken(Customer customer, string token, DateOnly ExpirationDate , RefreshToken Token)
        {
            try
            {
                var Result = await _context.RefreshTokens.Where(t => t.Id == Token.Id)
                    .ExecuteUpdateAsync(s => s.SetProperty(t => t.Token, token)
                    .SetProperty(t => t.ExpirationDate, ExpirationDate)
                    .SetProperty(t => t.IsActive, true));
                if (Result > 0) return IdentityResult.Success;
                else
                    return IdentityResult.Failed(new IdentityError { Description = "can't update customer refresh token" });
            }
            catch (DbUpdateException)
            {
                return IdentityResult.Failed(new IdentityError { Description = "can't update customer refresh token" });
            }
        }

        async public Task<IdentityResult> DeactivateToken(Customer customer)
        {
            return await UpdateTokenActiveStatus(customer, false);
        }
        async public Task<IdentityResult> ActivateToken(Customer customer)
        {
            return await UpdateTokenActiveStatus(customer,true);
        }
        async private Task<IdentityResult> UpdateTokenActiveStatus(Customer customer,bool IsActive)
        {
            var Token = await _context.CustomerRefreshTokens.AsNoTracking().Where(t => t.CustomerID == customer.CustomerID)
                .Select(t => t.Token).FirstOrDefaultAsync();
            if (Token == null) return IdentityResult.Failed
                    (new IdentityError
                    {
                        Description = "no token found"
                    });

            var Result = await _context.RefreshTokens.AsNoTracking().Where(t => t.Id == Token.Id)
                .ExecuteUpdateAsync(s => s.SetProperty(t => t.IsActive, IsActive));
            if (Result == 0)
                return IdentityResult.Failed
                    (new IdentityError
                    {
                        Description = "can't update token"
                    });
            else return IdentityResult.Success;
        }

        async public Task<Customer> GetCustomer(string RefreshToken)
        {
            if (string.IsNullOrEmpty(RefreshToken))
                return null;

            var Customer = await _context.CustomerRefreshTokens.Where(r=> r.Token.Token == RefreshToken &&r.Token.IsActive 
            && r.Token.ExpirationDate > DateOnly.FromDateTime(DateTime.Now) )
                .Select(r=>r.Customer).FirstOrDefaultAsync();


            return Customer;

        }
    }
}
