export interface UserProfile {
  id: number;
  fullName: string;
  email: string;
  role: 'AdminCorporativo' | 'GerenteSucursal' | 'Colaborador';
  branchId: number;
  branchName: string;
}

export interface Branch {
  id: number;
  code: string;
  name: string;
}

export interface QuizSummary {
  id: number;
  title: string;
  description?: string;
  quizType: 'Survey' | 'Exam';
  questionCount: number;
}

export interface QuizOption {
  id: number;
  questionId: number;
  optionText: string;
}

export interface QuizAnswer {
  questionId: number;
  selectedOptionId: number;
}

export interface QuizQuestion {
  id: number;
  quizId: number;
  prompt: string;
  sortOrder: number;
  options: QuizOption[];
}

export interface QuizDetail {
  id: number;
  title: string;
  description?: string;
  quizType: 'Survey' | 'Exam';
  questions: QuizQuestion[];
}

export interface QuizResultRow {
  submissionId: number;
  userId: number;
  userName: string;
  branchId: number;
  branchName: string;
  submittedAt: string;
  correctAnswers: number;
  totalQuestions: number;
  score: number;
}
