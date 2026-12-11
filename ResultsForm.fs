namespace QuizApp

open System
open System.Drawing
open System.Windows.Forms

/// Displays the completed quiz score and a per-question answer review.
/// Add this file after Question.fs and Scoring.fs in the F# project file.
module ResultsForm =

    let private createAnswerRow (question: Question, userAnswer: string) =
        let correct = Scoring.checkAnswer question userAnswer
        let correctAnswer = Question.correctAnswer question
        let submitted =
            if String.IsNullOrWhiteSpace userAnswer then "Not answered"
            else userAnswer.Trim()

        let card = Panel()
        card.Width <- 690
        card.Height <- 104
        card.Margin <- Padding(0, 0, 0, 12)
        card.Padding <- Padding(14, 10, 12, 10)
        card.BackColor <- if correct then Color.FromArgb(239, 250, 243) else Color.FromArgb(255, 243, 241)

        let prompt = Label()
        prompt.Text <- question.Prompt
        prompt.Font <- new Font("Segoe UI", 10.0f, FontStyle.Bold)
        prompt.AutoSize <- false
        prompt.Width <- 650
        prompt.Height <- 28
        prompt.Location <- Point(0, 0)

        let answer = Label()
        answer.Text <- sprintf "%s  Your answer: %s  |  Correct answer: %s"
                                (if correct then "Correct" else "Incorrect") submitted correctAnswer
        answer.ForeColor <- if correct then Color.FromArgb(24, 120, 73) else Color.FromArgb(170, 55, 45)
        answer.Font <- new Font("Segoe UI", 9.0f, FontStyle.Regular)
        answer.AutoSize <- false
        answer.Width <- 650
        answer.Height <- 28
        answer.Location <- Point(0, 34)

        card.Controls.Add prompt
        card.Controls.Add answer
        card

    /// Opens the results window for the submitted (question, answer) pairs.
    /// onRetake is called only when the user presses Retake Quiz.
    let show (answers: (Question * string) list) (onRetake: unit -> unit) =
        let score = Scoring.calculateScore answers
        let total = answers.Length
        let percentage = Scoring.calculatePercentage score total

        use form = new Form()
        form.Text <- "Quiz Results"
        form.StartPosition <- FormStartPosition.CenterParent
        form.ClientSize <- Size(760, 620)
        form.MinimumSize <- Size(600, 420)
        form.BackColor <- Color.White
        form.Font <- new Font("Segoe UI", 9.0f)

        let heading = Label()
        heading.Text <- "Quiz complete"
        heading.Font <- new Font("Segoe UI", 19.0f, FontStyle.Bold)
        heading.ForeColor <- Color.FromArgb(31, 48, 69)
        heading.AutoSize <- true
        heading.Location <- Point(28, 22)

        let summary = Label()
        summary.Text <- sprintf "Your score: %d / %d   (%d%%)" score total percentage
        summary.Font <- new Font("Segoe UI", 13.0f, FontStyle.Bold)
        summary.ForeColor <- Color.FromArgb(55, 91, 145)
        summary.AutoSize <- true
        summary.Location <- Point(30, 64)

        let list = FlowLayoutPanel()
        list.Location <- Point(28, 110)
        list.Size <- Size(704, 430)
        list.Anchor <- AnchorStyles.Top ||| AnchorStyles.Bottom ||| AnchorStyles.Left ||| AnchorStyles.Right
        list.AutoScroll <- true
        list.FlowDirection <- FlowDirection.TopDown
        list.WrapContents <- false
        list.BackColor <- Color.White
        answers
        |> List.iter (fun answer -> list.Controls.Add(createAnswerRow answer) |> ignore)

        let retake = Button()
        retake.Text <- "Retake Quiz"
        retake.Size <- Size(132, 38)
        retake.Location <- Point(596, 562)
        retake.Anchor <- AnchorStyles.Bottom ||| AnchorStyles.Right
        retake.DialogResult <- DialogResult.Retry
        retake.FlatStyle <- FlatStyle.Flat
        retake.BackColor <- Color.FromArgb(55, 91, 145)
        retake.ForeColor <- Color.White

        form.Controls.Add heading
        form.Controls.Add summary
        form.Controls.Add list
        form.Controls.Add retake
        form.CancelButton <- null
        form.AcceptButton <- retake

        if form.ShowDialog() = DialogResult.Retry then
            onRetake ()
