using System;
using System.Collections.Generic;
using System.Linq;

public class TV
{
    public void On() => Console.WriteLine("Телевизор включен.");
    public void Off() => Console.WriteLine("Телевизор выключен.");
    public void SetChannel(int channel) => Console.WriteLine($"Канал телевизора: {channel}");
    public void SetInput(string input) => Console.WriteLine($"Вход телевизора: {input}");
}

public class AudioSystem
{
    public void On() => Console.WriteLine("Аудиосистема включена.");
    public void Off() => Console.WriteLine("Аудиосистема выключена.");
    public void SetVolume(int volume) => Console.WriteLine($"Громкость: {volume}");
}

public class DVDPlayer
{
    public void Play() => Console.WriteLine("DVD воспроизводится.");
    public void Pause() => Console.WriteLine("DVD на паузе.");
    public void Stop() => Console.WriteLine("DVD остановлен.");
}

public class GameConsole
{
    public void On() => Console.WriteLine("Игровая консоль включена.");
    public void Off() => Console.WriteLine("Игровая консоль выключена.");
    public void StartGame(string game) => Console.WriteLine($"Запущена игра: {game}");
}

public class HomeTheaterFacade
{
    private TV _tv;
    private AudioSystem _audio;
    private DVDPlayer _dvd;
    private GameConsole _console;

    public HomeTheaterFacade(TV tv, AudioSystem audio, DVDPlayer dvd, GameConsole console)
    {
        _tv = tv;
        _audio = audio;
        _dvd = dvd;
        _console = console;
    }

    public void WatchMovie()
    {
        _tv.On();
        _audio.On();
        _audio.SetVolume(50);
        _dvd.Play();
    }

    public void TurnOffAll()
    {
        _tv.Off();
        _audio.Off();
        _dvd.Stop();
        _console.Off();
    }

    public void PlayGame(string game)
    {
        _tv.On();
        _audio.On();
        _audio.SetVolume(40);
        _console.On();
        _console.StartGame(game);
    }

    public void ListenToMusic()
    {
        _tv.On();
        _tv.SetInput("Аудио");
        _audio.On();
        _audio.SetVolume(60);
    }

    public void SetVolume(int volume) => _audio.SetVolume(volume);
}

public abstract class FileSystemComponent
{
    public string Name { get; protected set; } = string.Empty;
    public abstract void Display(int depth = 0);
    public abstract int GetSize();
}

public class FileComponent : FileSystemComponent
{
    private int _size;

    public FileComponent(string name, int size)
    {
        Name = name;
        _size = size;
    }

    public override void Display(int depth = 0)
    {
        Console.WriteLine($"{new string('-', depth)}Файл: {Name} ({_size} байт)");
    }

    public override int GetSize() => _size;
}

public class DirectoryComponent : FileSystemComponent
{
    private List<FileSystemComponent> _components = new List<FileSystemComponent>();

    public DirectoryComponent(string name)
    {
        Name = name;
    }

    public void Add(FileSystemComponent? component)
    {
        if (component == null)
        {
            Console.WriteLine("Ошибка: Попытка добавить пустой компонент (null).");
            return;
        }

        if (!_components.Contains(component))
        {
            _components.Add(component);
        }
        else
        {
            Console.WriteLine($"Ошибка: Компонент '{component.Name}' уже существует в папке '{Name}'.");
        }
    }

    public void Remove(FileSystemComponent? component)
    {
        if (component == null)
        {
            Console.WriteLine("Ошибка: Попытка удалить пустой компонент (null).");
            return;
        }

        if (_components.Contains(component))
        {
            _components.Remove(component);
        }
        else
        {
            Console.WriteLine($"Ошибка: Компонент '{component.Name}' не найден в папке '{Name}'.");
        }
    }

    public override void Display(int depth = 0)
    {
        Console.WriteLine($"{new string('-', depth)}Папка: {Name} (Общий размер: {GetSize()} байт)");
        foreach (var component in _components)
        {
            component.Display(depth + 2);
        }
    }

    public override int GetSize() => _components.Sum(c => c.GetSize());
}

class Program
{
    static void Main()
    {
        Console.WriteLine("--- Тест Фасада ---");
        var tv = new TV();
        var audio = new AudioSystem();
        var dvd = new DVDPlayer();
        var console = new GameConsole();

        var homeTheater = new HomeTheaterFacade(tv, audio, dvd, console);

        homeTheater.WatchMovie();
        Console.WriteLine();
        homeTheater.ListenToMusic();
        Console.WriteLine();
        homeTheater.TurnOffAll();

        Console.WriteLine("\n--- Тест Компоновщика ---");
        var rootDir = new DirectoryComponent("Корень");
        var docsDir = new DirectoryComponent("Документы");
        var gamesDir = new DirectoryComponent("Игры");

        var file1 = new FileComponent("Резюме.pdf", 1500);
        var file2 = new FileComponent("Фото.jpg", 3500);
        var file3 = new FileComponent("Save.dat", 500);

        docsDir.Add(file1);
        docsDir.Add(file2);
        gamesDir.Add(file3);

        rootDir.Add(docsDir);
        rootDir.Add(gamesDir);

        rootDir.Display();

        Console.WriteLine("\n--- Проверка дубликатов и null ---");
        docsDir.Add(file1);
        docsDir.Add(null);
    }
}