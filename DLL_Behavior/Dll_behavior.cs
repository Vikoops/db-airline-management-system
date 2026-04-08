
using System;

namespace DLL_Behavior
{
    public struct UserAccess
    {
        public bool Read { get; set; }
		public bool Write { get; set; }
		public bool Edit { get; set; }
		public bool Delete { get; set; }
	}

    public class Dll_behavior
    {
        protected UserAccess _userAccess;
        protected string _methodKey;
		public Dll_behavior(UserAccess userAccess, string methodKey)
        { 
            _userAccess = userAccess;
            _methodKey = methodKey;
		}

		public virtual void Call(object sender, EventArgs e)
        { }
    }
}
