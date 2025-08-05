using System;

namespace F.Net.Protocols.SSH
{
	public class SftpException : Exception
	{
		public int id;
		public String message;
		public SftpException (int id, String message):base() 
		{
			this.id=id;
			this.message=message;
		}
		public String toString()
		{
			return message;
		}
	}
}
