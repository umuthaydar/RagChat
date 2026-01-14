import { Header } from "@/components/shared/header";
import { Sidebar } from "@/components/shared/sidebar";
import AuthGuard from "@/features/auth/components/auth-guard";

export default function DashboardLayout({
  children,
}: {
  children: React.ReactNode;
}) {
  return (
    <AuthGuard>
      <div className="h-full relative">
        <div className="hidden h-full md:flex md:w-72 md:flex-col md:fixed md:inset-y-0 z-[80] bg-gray-900">
          <Sidebar />
        </div>

        <main className="md:pl-72 h-full">
          <Header />
          <div className="p-8 bg-gray-50/50 min-h-[calc(100vh-4rem)]">
            {children}
          </div>
        </main>
      </div>
    </AuthGuard>
  );
}