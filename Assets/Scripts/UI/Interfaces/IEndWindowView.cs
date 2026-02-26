using Cysharp.Threading.Tasks;

public interface IEndWindowView
{
    void Hide();
    UniTaskVoid Show();
}