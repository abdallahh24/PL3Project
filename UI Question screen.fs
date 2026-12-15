namespace QuizApp

open System
open System.Drawing
open System.Windows.Forms


module Member4QuestionScreen =

    let private primaryColor = Color.FromArgb(55, 91, 145)
    let private darkColor = Color.FromArgb(31, 48, 69)

    let private makeLabel text fontSize isBold foreColor location size =
        let label = Label()
        label.Text <- text
        label.Font <- new Font("Segoe UI", fontSize, if isBold then FontStyle.Bold else FontStyle.Regular)
        label.ForeColor <- foreColor
        label.Location <- location
        label.Size <- size
        label.AutoSize <- false
        label


    let private showStartScreen () =
        use form = new Form()
        form.Text <- "F# Quiz Application"
        form.StartPosition <- FormStartPosition.CenterScreen
        form.ClientSize <- Size(700, 430)
        form.MinimumSize <- Size(600, 400)
        form.BackColor <- Color.White
        form.Font <- new Font("Segoe UI", 10.0f)

        let title = makeLabel "Welcome to the F# Quiz!" 25.0f true darkColor (Point(55, 85)) (Size(590, 55))
        title.TextAlign <- ContentAlignment.MiddleCenter

        let subtitle = makeLabel "Test your knowledge with multiple-choice and written questions." 11.0f false Color.DimGray (Point(55, 155)) (Size(590, 45))
        subtitle.TextAlign <- ContentAlignment.MiddleCenter

        let startButton = Button()
        startButton.Text <- "Start Quiz"
        startButton.Font <- new Font("Segoe UI", 12.0f, FontStyle.Bold)
        startButton.Size <- Size(170, 48)
        startButton.Location <- Point(265, 250)
        startButton.BackColor <- primaryColor
        startButton.ForeColor <- Color.White
        startButton.FlatStyle <- FlatStyle.Flat
        startButton.FlatAppearance.BorderSize <- 0
        startButton.DialogResult <- DialogResult.OK

        let exitButton = Button()
        exitButton.Text <- "Exit"
        exitButton.Size <- Size(100, 36)
        exitButton.Location <- Point(300, 315)
        exitButton.DialogResult <- DialogResult.Cancel

        form.Controls.AddRange [| title; subtitle; startButton; exitButton |]
        form.AcceptButton <- startButton
        form.CancelButton <- exitButton
        form.ShowDialog() = DialogResult.OK


    let private showQuestion (question: Question) (questionNumber: int) (totalQuestions: int) =
        use form = new Form()
        form.Text <- "Quiz - Question"
        form.StartPosition <- FormStartPosition.CenterScreen
        form.ClientSize <- Size(760, 570)
        form.MinimumSize <- Size(650, 500)
        form.BackColor <- Color.White
        form.Font <- new Font("Segoe UI", 10.0f)

        let header = makeLabel "F# Knowledge Quiz" 19.0f true darkColor (Point(28, 20)) (Size(690, 38))
        let progress = makeLabel (sprintf "Question %d of %d" questionNumber totalQuestions) 10.0f true primaryColor (Point(30, 70)) (Size(680, 28))
        let prompt = makeLabel question.Prompt 13.0f true darkColor (Point(30, 120)) (Size(690, 85))

        let answerPanel = Panel()
        answerPanel.Location <- Point(30, 220)
        answerPanel.Size <- Size(690, 250)
        answerPanel.BackColor <- Color.FromArgb(247, 249, 252)
        answerPanel.Padding <- Padding(15)
        answerPanel.AutoScroll <- true

        let mutable getAnswer: unit -> string = fun () -> ""

        match question.QuestionType with
        | MultipleChoice (options, _) ->
            let radioButtons =
                options
                |> List.mapi (fun index optionText ->
                    let radio = RadioButton()
                    radio.Text <- optionText
                    radio.Font <- new Font("Segoe UI", 11.0f)
                    radio.Location <- Point(18, 18 + (index * 43))
                    radio.Size <- Size(640, 34)
                    radio.AutoSize <- false
                    answerPanel.Controls.Add radio
                    radio)

            getAnswer <- fun () ->
                radioButtons
                |> List.tryFind (fun radio -> radio.Checked)
                |> Option.map (fun radio -> radio.Text)
                |> Option.defaultValue ""

        | Written _ ->
            let instruction = makeLabel "Type your answer below:" 10.0f false Color.DimGray (Point(18, 20)) (Size(620, 28))
            let answerBox = TextBox()
            answerBox.Location <- Point(18, 58)
            answerBox.Size <- Size(620, 42)
            answerBox.Font <- new Font("Segoe UI", 11.0f)
            answerBox.Anchor <- AnchorStyles.Top ||| AnchorStyles.Left ||| AnchorStyles.Right
            answerPanel.Controls.Add instruction
            answerPanel.Controls.Add answerBox
            getAnswer <- fun () -> answerBox.Text.Trim()

        let nextButton = Button()
        nextButton.Text <- if questionNumber = totalQuestions then "Submit" else "Next"
        nextButton.Font <- new Font("Segoe UI", 10.0f, FontStyle.Bold)
        nextButton.Size <- Size(130, 42)
        nextButton.Location <- Point(590, 500)
        nextButton.Anchor <- AnchorStyles.Bottom ||| AnchorStyles.Right
        nextButton.BackColor <- primaryColor
        nextButton.ForeColor <- Color.White
        nextButton.FlatStyle <- FlatStyle.Flat
        nextButton.FlatAppearance.BorderSize <- 0

        let mutable submittedAnswer: string option = None
        nextButton.Click.Add(fun _ ->
            let answer = getAnswer ()
            if String.IsNullOrWhiteSpace answer then
                MessageBox.Show("Please enter or select an answer before continuing.", "Answer required", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                |> ignore
            else
                submittedAnswer <- Some answer
                form.DialogResult <- DialogResult.OK
                form.Close())

        form.Controls.AddRange [| header; progress; prompt; answerPanel; nextButton |]
        form.AcceptButton <- nextButton

        match form.ShowDialog() with
        | DialogResult.OK -> submittedAnswer
        | _ -> None

   
    let rec private runQuiz () =
        let questions = QuestionBank.getAll ()
        let mutable state = QuizFlow.initialState
        let mutable cancelled = false

        while not (QuizFlow.isFinished questions state) && not cancelled do
            match QuizFlow.getCurrentQuestion questions state with
            | None -> cancelled <- true
            | Some question ->
                let number = state.CurrentIndex + 1
                match showQuestion question number questions.Length with
                | Some answer ->
                    state <- QuizFlow.submitAnswer questions answer state
                    if number < questions.Length then
                        state <- QuizFlow.nextQuestion questions state
                | None -> cancelled <- true

        if not cancelled && QuizFlow.isFinished questions state then
            let answers =
                questions
                |> List.choose (fun question ->
                    Map.tryFind question.Id state.UserAnswers
                    |> Option.map (fun answer -> question, answer))
            ResultsForm.show answers runQuiz

    
    let show () =
        if showStartScreen () then
            runQuiz ()
