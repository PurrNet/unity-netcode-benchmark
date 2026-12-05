namespace Generated
{
    public static class FomoxaAdapters
    {
        public static void RegisterAll(global::Fomoxa.Networking.FomoxaRegistry registry)
        {
            registry.SetSchema(NetSchema.Build());
            foreach (FomoxaMessage message in Handshake.FomoxaMessages)
            {
                registry.SetName(message.Id, message.Name);
            }
            registry.SetCodec(MessageBundleNetAdapter.Instance);
            registry.SetCodec(ReliableAckNetAdapter.Instance);
            registry.SetCodec(LocalPeerNetAdapter.Instance);
            registry.SetCodec(ObjectSpawnNetAdapter.Instance);
            registry.SetCodec(ObjectSceneSpawnNetAdapter.Instance);
            registry.SetCodec(ObjectDespawnNetAdapter.Instance);
            registry.SetCodec(ObjectOwnerChangeNetAdapter.Instance);
            registry.SetCodec(ObjectSceneMoveNetAdapter.Instance);
            registry.SetCodec(ObjectParentChangeNetAdapter.Instance);
            registry.SetCodec(ObjectNestedSpawnNetAdapter.Instance);
            registry.SetCodec(StateDeltaNetAdapter.Instance);
            registry.SetCodec(StateResyncNetAdapter.Instance);
            registry.SetCodec(TransformFrameNetAdapter.Instance);
            registry.SetCodec(ObjectFrameNetAdapter.Instance);
            registry.SetCodec(ReliableObjectFrameNetAdapter.Instance);
            registry.SetCodec(TransformSettleNetAdapter.Instance);
            registry.SetCodec(TransformAuthorityNetAdapter.Instance);
            registry.SetCodec(AnimatorStateNetAdapter.Instance);
            registry.SetCodec(AnimatorAuthorityNetAdapter.Instance);
            registry.SetCodec(SceneLoadNetAdapter.Instance);
            registry.SetCodec(SceneUnloadNetAdapter.Instance);
            registry.SetCodec(SceneLoadedNetAdapter.Instance);
            registry.SetCodec(TickPingNetAdapter.Instance);
            registry.SetCodec(TickPongNetAdapter.Instance);
            registry.SetCodec(InputFramesNetAdapter.Instance);
            registry.SetCodec(ReconcileStateNetAdapter.Instance);
            registry.SetCodec(PeerLeaveNetAdapter.Instance);
            registry.SetCodec(FragmentStartNetAdapter.Instance);
            registry.SetCodec(FragmentPartNetAdapter.Instance);
            registry.SetCodec(SessionCloseNetAdapter.Instance);
            registry.SetCodec(SceneFileNetAdapter.Instance);
            registry.SetCodec(CollectionChangesNetAdapter.Instance);
            registry.SetCodec(CollectionContentNetAdapter.Instance);
            registry.SetCodec(CollectionContentsNetAdapter.Instance);
            registry.SetCodec(CollectionResyncNetAdapter.Instance);
            registry.SetCodec(BoolValueNetAdapter.Instance);
            registry.SetCodec(I8ValueNetAdapter.Instance);
            registry.SetCodec(U8ValueNetAdapter.Instance);
            registry.SetCodec(I16ValueNetAdapter.Instance);
            registry.SetCodec(U16ValueNetAdapter.Instance);
            registry.SetCodec(I32ValueNetAdapter.Instance);
            registry.SetCodec(U32ValueNetAdapter.Instance);
            registry.SetCodec(I64ValueNetAdapter.Instance);
            registry.SetCodec(U64ValueNetAdapter.Instance);
            registry.SetCodec(F32ValueNetAdapter.Instance);
            registry.SetCodec(F64ValueNetAdapter.Instance);
            registry.SetCodec(StringValueNetAdapter.Instance);
            registry.SetCodec(PeerTransferNetAdapter.Instance);
            registry.SetCodec(TransferTicketNetAdapter.Instance);
            registry.SetCodec(ConnectTokenNetAdapter.Instance);
            registry.SetCodec(ConnectTokenSecretNetAdapter.Instance);
            registry.SetCodec(ConnectionGrantNetAdapter.Instance);
            registry.Channels.Set(AnimatorAuthorityNetCodec.MessageId, global::Fomoxa.Networking.Channel.ReliableOrdered);
            registry.Channels.Set(AnimatorStateNetCodec.MessageId, global::Fomoxa.Networking.Channel.ReliableOrdered);
            registry.Channels.Set(CollectionChangesNetCodec.MessageId, global::Fomoxa.Networking.Channel.ReliableOrdered);
            registry.Channels.Set(CollectionContentNetCodec.MessageId, global::Fomoxa.Networking.Channel.ReliableOrdered);
            registry.Channels.Set(CollectionResyncNetCodec.MessageId, global::Fomoxa.Networking.Channel.ReliableOrdered);
            registry.Channels.Set(FragmentPartNetCodec.MessageId, global::Fomoxa.Networking.Channel.ReliableOrdered);
            registry.Channels.Set(FragmentStartNetCodec.MessageId, global::Fomoxa.Networking.Channel.ReliableOrdered);
            registry.Channels.Set(LocalPeerNetCodec.MessageId, global::Fomoxa.Networking.Channel.ReliableOrdered);
            registry.Channels.Set(ObjectDespawnNetCodec.MessageId, global::Fomoxa.Networking.Channel.ReliableOrdered);
            registry.Channels.Set(ObjectNestedSpawnNetCodec.MessageId, global::Fomoxa.Networking.Channel.ReliableOrdered);
            registry.Channels.Set(ObjectOwnerChangeNetCodec.MessageId, global::Fomoxa.Networking.Channel.ReliableOrdered);
            registry.Channels.Set(ObjectParentChangeNetCodec.MessageId, global::Fomoxa.Networking.Channel.ReliableOrdered);
            registry.Channels.Set(ObjectSceneMoveNetCodec.MessageId, global::Fomoxa.Networking.Channel.ReliableOrdered);
            registry.Channels.Set(ObjectSceneSpawnNetCodec.MessageId, global::Fomoxa.Networking.Channel.ReliableOrdered);
            registry.Channels.Set(ObjectSpawnNetCodec.MessageId, global::Fomoxa.Networking.Channel.ReliableOrdered);
            registry.Channels.Set(PeerTransferNetCodec.MessageId, global::Fomoxa.Networking.Channel.ReliableOrdered);
            registry.Channels.Set(ReliableObjectFrameNetCodec.MessageId, global::Fomoxa.Networking.Channel.ReliableOrdered);
            registry.Channels.Set(SceneLoadNetCodec.MessageId, global::Fomoxa.Networking.Channel.ReliableOrdered);
            registry.Channels.Set(SceneLoadedNetCodec.MessageId, global::Fomoxa.Networking.Channel.ReliableOrdered);
            registry.Channels.Set(SceneUnloadNetCodec.MessageId, global::Fomoxa.Networking.Channel.ReliableOrdered);
            registry.Channels.Set(SessionCloseNetCodec.MessageId, global::Fomoxa.Networking.Channel.ReliableOrdered);
            registry.Channels.Set(StateDeltaNetCodec.MessageId, global::Fomoxa.Networking.Channel.ReliableOrdered);
            registry.Channels.Set(StateResyncNetCodec.MessageId, global::Fomoxa.Networking.Channel.ReliableOrdered);
            registry.Channels.Set(TransformAuthorityNetCodec.MessageId, global::Fomoxa.Networking.Channel.ReliableOrdered);
            registry.Channels.Set(TransformSettleNetCodec.MessageId, global::Fomoxa.Networking.Channel.ReliableOrdered);
            registry.Channels.Set(SendRPCBehaviourServerInputNetCodec.MessageId, global::Fomoxa.Networking.Channel.ReliableOrdered);
            registry.Rpcs.Set("SendRPCBehaviour", "ServerInput", SendRPCBehaviourServerInputNetCodec.MessageId);
            registry.Channels.Set(SendRPCBehaviourSomeDataNetCodec.MessageId, global::Fomoxa.Networking.Channel.ReliableOrdered);
            registry.Rpcs.Set("SendRPCBehaviour", "SomeData", SendRPCBehaviourSomeDataNetCodec.MessageId);
            registry.Channels.Set(SendRPCBehaviourStateNetCodec.MessageId, global::Fomoxa.Networking.Channel.ReliableOrdered);
        }
    }
}
