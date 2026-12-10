namespace QuizApp

/// Scoring functions for quiz answers.
module Scoring =

    /// Checks if the user's answer is correct.
    let checkAnswer (question: Question) (userAnswer: string) =
        if System.String.IsNullOrWhiteSpace userAnswer then
            false
        else
            match question.QuestionType with
            | MultipleChoice (options, correctIndex) ->
                if correctIndex >= 0 && correctIndex < options.Length then
                    options.[correctIndex] = userAnswer
                else
                    false
            | Written acceptedAnswers ->
                acceptedAnswers
                |> List.exists (fun answer ->
                    not (System.String.IsNullOrWhiteSpace answer)
                    && System.String.Equals(
                        answer.Trim(),
                        userAnswer.Trim(),
                        System.StringComparison.OrdinalIgnoreCase
                    ))

    /// Counts the correct answers.
    let calculateScore (answers: (Question * string) list) =
        answers
        |> List.sumBy (fun (question, userAnswer) ->
            if checkAnswer question userAnswer then 1 else 0)

    /// Calculates the score as a percentage.
    let calculatePercentage (score: int) (totalQuestions: int) =
        if totalQuestions = 0 then
            0
        else
            score * 100 / totalQuestions
