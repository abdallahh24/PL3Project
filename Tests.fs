namespace QuizApp

open System

module QuizTests =

    let private assertTrue condition message =
        if not condition then
            failwithf "Test failed: %s" message

    let private assertEqual expected actual message =
        if expected <> actual then
            failwithf "Test failed (%s): expected %A, but got %A" message expected actual

    let testScoring () =
        let questions = QuestionBank.getAll ()
        let mcq1 = questions[0]
        let mcq2 = questions[1]
        let written1 = questions[2]
        let written2 = questions[3]

        assertEqual true (Scoring.checkAnswer mcq1 "let") "MCQ exact match"
        assertEqual false (Scoring.checkAnswer mcq1 "const") "MCQ wrong answer"
        assertEqual false (Scoring.checkAnswer mcq1 "") "MCQ empty answer"

        assertEqual true (Scoring.checkAnswer written1 "  MUTABLE  ") "Written trimmed & case-insensitive"
        assertEqual true (Scoring.checkAnswer written2 "  A Variable ") "Written alternative answer"
        assertEqual false (Scoring.checkAnswer written1 "let") "Written wrong answer"

        let submission =
            [ mcq1, "let"
              mcq2, "Map"
              written1, " MUTABLE "
              written2, "wrong" ]

        let score = Scoring.calculateScore submission
        let pct = Scoring.calculatePercentage score submission.Length
        assertEqual 3 score "Score calculation (3/4)"
        assertEqual 75 pct "Percentage calculation (75%)"
        assertEqual 0 (Scoring.calculatePercentage 0 0) "Zero total questions percentage"

    let testQuizFlow () =
        let questions = QuestionBank.getAll ()
        let s0 = QuizFlow.initialState

        assertEqual 0 s0.CurrentIndex "Initial index"
        assertEqual 0 s0.Score "Initial score"
        assertEqual false (QuizFlow.isFinished questions s0) "Not finished initially"
        assertEqual (Some questions[0]) (QuizFlow.getCurrentQuestion questions s0) "Current question 0"

        let blockedNext = QuizFlow.nextQuestion questions s0
        assertEqual 0 blockedNext.CurrentIndex "Next blocked without answer"

        let s1 = QuizFlow.submitAnswer questions "let" s0
        assertEqual 1 s1.Score "Score after first right answer"
        assertEqual 1 (QuizFlow.getAnsweredCount s1) "Answered count is 1"

        let dup = QuizFlow.submitAnswer questions "const" s1
        assertEqual 1 dup.Score "Duplicate answer ignored"

        let s2 = QuizFlow.nextQuestion questions s1
        assertEqual 1 s2.CurrentIndex "Moved to question index 1"

        let sFinal =
            s2
            |> QuizFlow.submitAnswer questions "Map"
            |> QuizFlow.nextQuestion questions
            |> QuizFlow.submitAnswer questions "mutable"
            |> QuizFlow.nextQuestion questions
            |> QuizFlow.submitAnswer questions "variable"
            |> QuizFlow.nextQuestion questions

        assertEqual true (QuizFlow.isFinished questions sFinal) "Quiz finished after last question"
        assertEqual 4 sFinal.Score "Full score 4/4"

        let resetState = QuizFlow.restart ()
        assertEqual s0 resetState "Restart resets state"

    let testQuestionBank () =
        let all = QuestionBank.getAll ()
        assertEqual 4 all.Length "Question bank count"
        assertTrue (Option.isSome (QuestionBank.tryFindById "MCQ-01")) "Find by ID case-insensitive"
        assertEqual "let" (Question.correctAnswer all[0]) "Correct answer helper MCQ"
        assertEqual "mutable" (Question.correctAnswer all[2]) "Correct answer helper Written"

    let runAllTests () =
        testScoring ()
        testQuizFlow ()
        testQuestionBank ()
        true
