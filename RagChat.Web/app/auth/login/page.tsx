import LoginForm from "@/features/auth/components/login-form";
import { LayoutDashboard } from "lucide-react";

export default function LoginPage() {
  return (
    <div className="flex min-h-screen items-center justify-center bg-gray-50 p-4">
      <div className="w-full max-w-md space-y-8">
        <div className="flex flex-col items-center text-center">
           <div className="p-3 bg-white rounded-xl shadow-sm mb-4">
              <LayoutDashboard className="w-10 h-10 text-primary" />
           </div>
           <h1 className="text-3xl font-bold text-gray-900 tracking-tight">RAG Chat App</h1>
           <p className="text-gray-500 mt-2 text-sm">Sign in to the enterprise knowledge system</p>
        </div>
        
        <LoginForm />
      </div>
    </div>
  );
}