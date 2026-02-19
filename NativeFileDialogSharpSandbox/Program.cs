using NativeFileDialogSharp;

namespace NativeFileDialogSharpSandbox
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            RunTest();
            // PrintResult(Dialog.FileOpenMultiple("pdf", null));
            // PrintResult(Dialog.FileOpen(null));
            // PrintResult(Dialog.FileSave(null));
            // PrintResult(Dialog.FolderPicker(null));
        }

        private static void PrintResult(DialogResult result)
        {
            Console.WriteLine($"Path: {result.Path}, IsError {result.IsError}, IsOk {result.IsOk}, IsCancelled {result.IsCancelled}, ErrorMessage {result.ErrorMessage}");
            if (result.Paths != null)
            {
                Console.WriteLine("Paths");
                Console.WriteLine(string.Join("\n", result.Paths));
            }
        }


        private static DialogResult OpenDialog(string? filterList = null, string? defaultPath = null) 
        {
            var dialogResult = Dialog.FileOpen(filterList, defaultPath);
            return dialogResult;
        }

        public static bool TryOpenDialog(out DialogResult? dialogResult, string? filterList = null, string? defaultPath = null) 
        {
            dialogResult = OpenDialog(filterList, defaultPath);
            return dialogResult.IsOk;
        }

        private static void RunTest() 
        {
            var desktopDir = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            var status = TryOpenDialog(
                out DialogResult? dialogResult,
                filterList: "bamc", 
                defaultPath: desktopDir
            );

            if (!status || dialogResult == null) 
            {
                var cancelled = dialogResult?.IsCancelled ?? false;
                var errored = dialogResult?.ErrorMessage != null;
                var message = 
                    cancelled ? "Operation cancelled." : 
                    errored ? dialogResult!.ErrorMessage : 
                    "Unspecified";

                Console.WriteLine
                (
                    string.Join(Environment.NewLine, [
                        "Unable to complete the OpenFileDialog process.",
                        "Error Log:",
                        message
                    ])
                );
                Environment.Exit(1);
            }

            Console.WriteLine($"Selected file path: {dialogResult.Path}");
        }


    }
}
