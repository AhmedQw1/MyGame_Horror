import {edit} from './rep.mjs';
edit('Scripts/PlayerAvatar.cs',[[`        [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Owner)] void UseRpc(NetworkBehaviourReference what)`,`        /// <summary>Lets the test ask for things a player could never reach.</summary>
        public void SendUseForTest(Interactable it) => UseRpc(it);
        [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Owner)] void UseRpc(NetworkBehaviourReference what)`]]);
