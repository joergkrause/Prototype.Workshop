using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace Prototype.Workshop.BusinessLogic.Exceptions;

public class DatabaseException : Exception
{
  public override IDictionary Data => new Dictionary<string, string> { { "Id", "Db" } };
}
