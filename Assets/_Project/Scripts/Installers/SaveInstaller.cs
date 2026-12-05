
using Zenject;

public class SaveInstaller : MonoInstaller
{
    public override void InstallBindings()
    {
        SignalBusInstaller.Install(Container);

        Container.DeclareSignal<PlayerMovedSignal>()
            .OptionalSubscriber();

        Container.DeclareSignal<MoveCountChangedSignal>()
            .OptionalSubscriber();

        Container.DeclareSignal<LevelCompletedSignal>();

        Container.DeclareSignal<LevelFailedSignal>();

        Container.Bind<SaveService>()
            .AsSingle()
            .NonLazy();
    }
}
