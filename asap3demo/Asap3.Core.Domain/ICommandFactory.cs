using System;
using System.Collections.Generic;
using System.Text;

namespace Asap3.Core.Domain
{
    public interface ICommandFactory
    {
        IAsap3CommandAuSy CreateReadCommand(CommandEnum commandEnum, byte[] parameter);
    }
}
