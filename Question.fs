namespace QuizApp

/// A question's answer format and its correct answer data.
type QuestionType =
    | MultipleChoice of options: string list * correctOptionIndex: int
    | Written of acceptedAnswers: string list

/// One quiz question, represented with a discriminated union for its type.
type Question =
    { Id: string
      Prompt: string
      QuestionType: QuestionType }

module Question =
    /// Validates the shared fields and the answer data for a question.
    let validate (question: Question) =
        if System.String.IsNullOrWhiteSpace question.Id then
            invalidArg "Id" "Question ID is required."
        if System.String.IsNullOrWhiteSpace question.Prompt then
            invalidArg "Prompt" "Question prompt is required."

        match question.QuestionType with
        | MultipleChoice (options, correctIndex) ->
            if options.Length < 2 then
                invalidArg "options" "At least two options are required."
            if options |> List.exists System.String.IsNullOrWhiteSpace then
                invalidArg "options" "Options cannot be empty."
            if correctIndex < 0 || correctIndex >= options.Length then
                invalidArg "correctOptionIndex" "Correct option index is outside the options list."
        | Written acceptedAnswers ->
            if acceptedAnswers |> List.forall System.String.IsNullOrWhiteSpace then
                invalidArg "acceptedAnswers" "At least one accepted answer is required."

    /// Returns the display form of the primary correct answer.
    let correctAnswer (question: Question) =
        match question.QuestionType with
        | MultipleChoice (options, correctIndex) -> options[correctIndex]
        | Written acceptedAnswers -> acceptedAnswers |> List.find (System.String.IsNullOrWhiteSpace >> not)
