using System;
using ProdFact.CodexBridge.Models;

namespace ProdFact.CodexBridge.Commands {
    public interface ICommand {
        void Execute(CommandRequest request, Action<CommandResponse> onProgress, Action<CommandResponse> onComplete);
    }
}
