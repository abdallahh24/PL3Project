namespace QuizApp

/// Sample question bank for the quiz application.
module QuestionBank =
    let private questions =
        [ { Id = "mcq-01"
            Prompt = "Which F# keyword declares a value that cannot be reassigned after initialization?"
            QuestionType = MultipleChoice ([ "let"; "const"; "mutable"; "static" ], 0) }
          { Id = "mcq-02"
            Prompt = "Which F# collection stores unique keys paired with values?"
            QuestionType = MultipleChoice ([ "list"; "array"; "Map"; "set" ], 2) }
          { Id = "written-01"
            Prompt = "What F# keyword declares a mutable value?"
            QuestionType = Written [ "mutable" ] }
          { Id = "written-02"
            Prompt = "What do we call a named storage location whose value can change while a program runs?"
            QuestionType = Written [ "variable"; "a variable" ] } ]

    do questions |> List.iter Question.validate

    /// Returns the sample questions in display order.
    let getAll () = questions

    /// Finds a question by its stable ID, ignoring letter case.
    let tryFindById (id: string) =
        questions
        |> List.tryFind (fun question -> System.String.Equals(question.Id, id, System.StringComparison.OrdinalIgnoreCase))


