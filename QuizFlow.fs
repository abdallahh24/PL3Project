namespace QuizApp

module QuizFlow =

    type QuizState =
        {
            CurrentIndex: int
            Score: int
            UserAnswers: Map<string, string>
        }

    let initialState =
        {
            CurrentIndex = 0
            Score = 0
            UserAnswers = Map.empty
        }

    let getCurrentQuestion (questions: Question list) (state: QuizState) =
        List.tryItem state.CurrentIndex questions

    let isFinished (questions: Question list) (state: QuizState) =
        state.CurrentIndex >= List.length questions

    let submitAnswer
        (questions: Question list)
        (userAnswer: string)
        (state: QuizState) =

        match getCurrentQuestion questions state with
        | None -> state
        | Some question when Map.containsKey question.Id state.UserAnswers ->
            state
        | Some question ->
            let correct = Scoring.checkAnswer question userAnswer
            {
                state with
                    Score = state.Score + (if correct then 1 else 0)
                    UserAnswers =
                        Map.add question.Id userAnswer state.UserAnswers
            }

    let nextQuestion
        (questions: Question list)
        (state: QuizState) =

        match getCurrentQuestion questions state with
        | Some question when Map.containsKey question.Id state.UserAnswers ->
            {
                state with
                    CurrentIndex = state.CurrentIndex + 1
            }
        | _ -> state

    let restart () =
        initialState

    let getAnsweredCount (state: QuizState) =
        Map.count state.UserAnswers
