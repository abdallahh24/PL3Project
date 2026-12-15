namespace QuizApp

open System
open System.Windows.Forms

module Program =

    [<STAThread>]
    [<EntryPoint>]
    let main _ =
        if QuizTests.runAllTests () then
            printfn "All quiz tests passed successfully!"

        Application.EnableVisualStyles()
        Application.SetCompatibleTextRenderingDefault(false)
        Member4QuestionScreen.show ()
        0
