namespace Assets.Scripts.Droodism.BackGround.Interface
{
    public interface IBackGroudCalculate
    {
        bool IsBackgroundUpdateEnabled { get; }
        
        void BackgroundUpdate(double elapsedSeconds);
    }
}
