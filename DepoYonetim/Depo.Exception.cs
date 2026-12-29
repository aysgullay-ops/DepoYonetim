using System;

namespace DepoYonetim
{
    
    public class DepoException : Exception
    {
        public DepoException(string mesaj) : base(mesaj) { }
    }
}
