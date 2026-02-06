using WebApplication4.Repositories;
using WebApplication4.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;

namespace WebApplication4.Services
{
    public class LoginServices
    {
        private readonly LoginRepository _loginPageRepository;

        public LoginServices(LoginRepository loginPageRepository)
        {
            _loginPageRepository = loginPageRepository;
        }


        public async Task<bool> LoginCheck(string userID,string password)
        {
                UserAccount user =await _loginPageRepository.GetUserData(userID);
                if(user is null)
                {
                    Console.WriteLine("User not found");
                return false;
                }
                else if(userID.Equals($"{user.Email}") && password.Equals(user.Password))
                {
                    return true;
                }
                else
                {
                Console.WriteLine("Please Enter Correct Credentials");
                    return false;
                }
        }
        public async Task<UserAccount> GetUserData(string userID)
        {
            UserAccount user = await _loginPageRepository.GetUserData(userID);
            return user;
        }
    }
}
