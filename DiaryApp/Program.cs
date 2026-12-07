using System.IO;
bool check = true;string number = "";string filename= "";

Console.WriteLine();
do
{
    try{
        string diaryPath = "diary.txt";
        Console.WriteLine("1. Добавить запись| 2. Показать все записи| 3. Очистить дневник| 0. Выход");
        
        while (int.TryParse(number,out int chislo)!=true){
            Console.Write("Введите число: ");
            number = Console.ReadLine()!;
            Console.WriteLine("\n");        
        }
        
        switch(number){
            case "1":
                ChoiceOption(ref number);break;

            case "2":
                Console.Write("Введите название файла(с расширением): ");
                filename = Console.ReadLine()!;
                Console.WriteLine("\n");
                ShowMeAll(filename,ref number);break;

            case "3":
                Console.Write("Введите название файла(с расширением): ");
                filename = Console.ReadLine()!;
                Console.WriteLine("\n");
                FileErase(filename,ref number);break;

            case "0":
                check=false;break;

            default:
                Console.WriteLine("\nТакого числа нет в списке\n");number =""; break;
        }
    }
    catch(IOException){
        Console.WriteLine("Ошибка чтения файлов");
    }catch(Exception){
        Console.WriteLine("Непредвиденная ошибка");
    }
    
}
while (check);

void ShowMeAll(string fileName,ref string number){
    if(File.Exists(fileName)){
        string content = File.ReadAllText(fileName);
        Console.WriteLine(content);number = "";
        Console.WriteLine("\n");
    }else{
        Console.WriteLine("Такого файла нет\n"); number = "";
    }
}

void FileErase(string filename,ref string number){
    if (File.Exists(filename)){
        File.Delete(filename);number = "";
        Console.WriteLine("\n");
    }else{
        Console.WriteLine("Такого файла нет\n");number = "";
    }
}

void ChoiceOption(ref string number){
    Console.WriteLine("1.Создать новый файл с записью| 2.Добавить запись в существующий файл| 0.Выход");number = "";
    string numbr = "";
    while (int.TryParse(numbr,out int chslo)!=true){
        Console.Write("Введите число: ");
        numbr = Console.ReadLine()!;
        Console.WriteLine("\n");
    }
    
    switch(numbr){
        case "1":
            CreateFile();break;

        case "2":
            AppendFile();break;

        case "0":
            Console.WriteLine("Выход\n");break;

        default:
            Console.WriteLine("Такого числа в списке нет\n");number = "1";break;
    }
}

void CreateFile() {
    string filename = ""; string text;
    Console.Write("Введите название файла(с расширением): ");
    filename = Console.ReadLine()!;
    Console.Write("\nВведите сообщение: ");
    text = Console.ReadLine()!;

    File.WriteAllText(filename, $"Создание файла: {DateTime.Now:dd.MM.yyyy HH:mm}\n{text}");
    Console.WriteLine("\n");
}

void AppendFile(){
    string filename = ""; string text;
    Console.Write("Введите название файла(с расширением): ");
    filename = Console.ReadLine()!;
    if(File.Exists(filename)){
        Console.Write("\nВведите сообщение: ");
        text = Console.ReadLine()!;

        File.AppendAllText(filename, $"\nДобавление записи: {DateTime.Now:dd.MM.yyyy HH:mm}\n{text}");
        Console.WriteLine("\n");
    }else{
        Console.WriteLine("Такого файла нет");
    }
}