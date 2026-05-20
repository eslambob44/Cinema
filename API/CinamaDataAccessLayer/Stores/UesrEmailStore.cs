using CinamaDataAccessLayer.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CinamaDataAccessLayer.Stores
{
    public class UesrEmailStore : IUserStore<Customer>, IUserEmailStore<Customer>, IUserPasswordStore<Customer>
    {
        private readonly ApplicationDbContext _context;

        public UesrEmailStore(ApplicationDbContext DbContext)
        {
            _context = DbContext;
        }

        public async Task<IdentityResult> CreateAsync(
        Customer user,
        CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (user.BirthDate >  DateOnly.FromDateTime(DateTime.Now))
                return IdentityResult.Failed(new IdentityError
                {
                    Code = "Invalid date of birth",
                    Description = "Date of birth is invalid"
                });

            try
            {
                user.NormalizedUserName = user.UserName.ToUpper();
                user.NormalizedEmail = user.Email.ToUpper();
                await _context.Customers.AddAsync(user, cancellationToken);
                await _context.SaveChangesAsync(cancellationToken);

                return IdentityResult.Success;
            }
            catch (DbUpdateException ex) when (IsDuplicateKey(ex))
            {
                return IdentityResult.Failed(
                    new IdentityError
                    {
                        Code = "DuplicateUser",
                        Description = "Username or email already exists."
                    });
            }
        }
        private static bool IsDuplicateKey(DbUpdateException ex)
        {
            if (ex.InnerException is SqlException sqlEx)
            {
                return sqlEx.Number == 2627 || sqlEx.Number == 2601;
            }
            return false;
        }


        async public Task<IdentityResult> DeleteAsync(Customer user, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            try
            {
                int Count = await _context.Customers.Where(u => u.CustomerID == user.CustomerID)
                    .ExecuteDeleteAsync(cancellationToken);
                if (Count > 0) return IdentityResult.Success;
                else return IdentityResult.Failed(new IdentityError { Description = "No user found to delete" });
            }
            catch (DbUpdateException)
            {
                return IdentityResult.Failed(
                    new IdentityError
                    {
                        Code = "DeleteFailed",
                        Description = "Failed to delete the user."
                    });
            }
        }

        public void Dispose()
        {
            _context.Dispose();
        }

        public async Task<Customer?> FindByEmailAsync(string normalizedEmail, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var Customer = await _context.Customers.AsNoTracking()
                .FirstOrDefaultAsync(c => c.NormalizedEmail == normalizedEmail, cancellationToken);

            return Customer;


        }

        async public Task<Customer?> FindByIdAsync(string userId, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            int CustomerID = int.Parse(userId);

            var Customer = await _context.Customers.AsNoTracking()
                .FirstOrDefaultAsync(c => c.CustomerID == CustomerID, cancellationToken);
            return Customer;

        }

        async public Task<Customer?> FindByNameAsync(string normalizedUserName, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();


            var Customer = await _context.Customers.AsNoTracking()
                .FirstOrDefaultAsync(c => c.NormalizedUserName == normalizedUserName, cancellationToken);
            return Customer;
        }

        public Task<string?> GetEmailAsync(Customer user, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return Task.FromResult(user?.Email);
        }

        public Task<bool> GetEmailConfirmedAsync(Customer user, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return Task.FromResult(user.EmailConfirmed);
        }

        public Task<string?> GetNormalizedEmailAsync(Customer user, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return Task.FromResult(user?.NormalizedEmail);
        }

        public Task<string?> GetNormalizedUserNameAsync(Customer user, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return Task.FromResult(user?.NormalizedUserName);
        }

        public Task<string> GetUserIdAsync(Customer user, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return Task.FromResult(user?.CustomerID.ToString());
        }

        public Task<string?> GetUserNameAsync(Customer user, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return Task.FromResult(user?.UserName);
        }

        public Task SetEmailAsync(Customer user, string? email, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (user == null) throw new ArgumentNullException();
            else user.Email = email;
            return Task.CompletedTask;
        }

        public Task SetEmailConfirmedAsync(Customer user, bool confirmed, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (user == null) throw new ArgumentNullException();
            else user.EmailConfirmed = confirmed;
            return Task.CompletedTask;
        }

        public Task SetNormalizedEmailAsync(Customer user, string? normalizedEmail, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (user == null) throw new ArgumentNullException();
            else user.NormalizedEmail = normalizedEmail;
            return Task.CompletedTask;
        }

        public Task SetNormalizedUserNameAsync(Customer user, string? normalizedName, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (user == null) throw new ArgumentNullException();
            else user.NormalizedUserName = normalizedName;
            return Task.CompletedTask;
        }

        public Task SetUserNameAsync(Customer user, string? userName, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (user == null) throw new ArgumentNullException();
            else user.UserName = userName;
            return Task.CompletedTask;
        }

        public async Task<IdentityResult> UpdateAsync(Customer user, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (user.BirthDate > DateOnly.FromDateTime(DateTime.Now))
                return IdentityResult.Failed(new IdentityError
                {
                    Code = "Invalid date of birth",
                    Description = "Date of birth is invalid"
                });
            try
            {
                user.NormalizedUserName = user.UserName.ToUpper();
                user.NormalizedEmail = user.Email.ToUpper();
                _context.Update(user);
                int count = await _context.SaveChangesAsync(cancellationToken);
                if (count > 0) return IdentityResult.Success;
                else return IdentityResult.Failed(
                    new IdentityError
                    {
                        Description = "no customer found to update"
                    }
                    );
            } catch (DbUpdateException)
            {
                return IdentityResult.Failed(new IdentityError
                {
                    Description = "can't update customer"
                });
            }
        }

        public Task SetPasswordHashAsync(Customer user, string? passwordHash, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (user == null) throw new ArgumentNullException();
            else user.HashedPassword = passwordHash;
            return Task.CompletedTask;

        }

        public Task<string?> GetPasswordHashAsync(Customer user, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (user == null) throw new ArgumentNullException();
            else return Task.FromResult(user.HashedPassword);
        }

        public Task<bool> HasPasswordAsync(Customer user, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (user == null || string.IsNullOrEmpty(user.HashedPassword))
                return Task.FromResult(false);
            else return Task.FromResult(true);
        }

        
    }
}
