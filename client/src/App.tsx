import { QueryClient, QueryClientProvider } from '@tanstack/react-query';
import { BrowserRouter, Routes, Route, NavLink } from 'react-router-dom';
import Dashboard from './pages/Dashboard';
import Companies from './pages/Companies';
import Projects from './pages/Projects';
import MasterData from './pages/MasterData';
import ChartOfAccounts from './pages/ChartOfAccounts';
import JournalEntries from './pages/JournalEntries';
import Invoices from './pages/Invoices';
import Reports from './pages/Reports';
import Employees from './pages/Employees';
import Payments from './pages/Payments';
import AssetsInventory from './pages/AssetsInventory';
import Banking from './pages/Banking';
import Login from './pages/Login';
import AuditLogs from './pages/AuditLogs';
import Consolidation from './pages/Consolidation';
import UsersPage from './pages/Users';
import Roles from './pages/Roles';
import Permissions from './pages/Permissions';
// New Enhanced Pages
import InventoryBatches from './pages/InventoryBatches';
import EmployeeAttendance from './pages/EmployeeAttendance';
import BankReconciliation from './pages/BankReconciliation';
import SecurityEvents from './pages/SecurityEvents';
import {
  LayoutDashboard, Building2, FolderKanban, Database,
  FileText, Landmark, Receipt, Wallet, Settings,
  PieChart, ChevronLeft, Menu, Users as UsersIcon, Package, Search,
  Shield, TrendingUp, LogOut
} from 'lucide-react';
import { useState } from 'react';
import { SearchProvider, useSearch } from './context/SearchContext';
import { AuthProvider, useAuth } from './context/AuthContext';
import { ProtectedRoute } from './components/ProtectedRoute';

const queryClient = new QueryClient();

function App() {
  const [isSidebarOpen, setSidebarOpen] = useState(true);

  return (
    <QueryClientProvider client={queryClient}>
      <AuthProvider>
        <SearchProvider>
          <BrowserRouter>
            <Routes>
              <Route path="/login" element={<Login />} />
              <Route
                path="/*"
                element={
                  <ProtectedRoute>
                    <div className="flex h-screen bg-background text-foreground overflow-hidden" dir="rtl">
                      <AppContent isSidebarOpen={isSidebarOpen} setSidebarOpen={setSidebarOpen} />
                    </div>
                  </ProtectedRoute>
                }
              />
            </Routes>
          </BrowserRouter>
        </SearchProvider>
      </AuthProvider>
    </QueryClientProvider>
  );
}

// Extracting Content to use Search Context
function AppContent({ isSidebarOpen, setSidebarOpen }: any) {
  const { searchTerm, setSearchTerm } = useSearch();
  const { user, logout } = useAuth();

  return (
    <>
      <aside className={`
            ${isSidebarOpen ? 'w-64' : 'w-20'} 
            bg-white border-l border-border flex flex-col transition-all duration-300 ease-in-out z-30
          `}>
        {/* Logo Section */}
        <div className="p-6 border-b border-gray-100 flex items-center justify-between">
          {isSidebarOpen && (
            <h1 className="text-xl font-bold bg-gradient-to-l from-blue-600 to-indigo-600 bg-clip-text text-transparent truncate">
              أنس سيرت للمحاسبة
            </h1>
          )}
          <button
            onClick={() => setSidebarOpen(!isSidebarOpen)}
            className="p-2 hover:bg-accent rounded-lg text-gray-400 transition-colors"
          >
            {isSidebarOpen ? <ChevronLeft size={20} /> : <Menu size={20} />}
          </button>
        </div>

        {/* Navigation */}
        <nav className="flex-1 p-4 space-y-1 overflow-y-auto">
          <NavItem to="/" icon={<LayoutDashboard size={20} />} label="لوحة التحكم" isOpen={isSidebarOpen} />
          <NavItem to="/companies" icon={<Building2 size={20} />} label="الشركات" isOpen={isSidebarOpen} />
          <NavItem to="/projects" icon={<FolderKanban size={20} />} label="المشاريع" isOpen={isSidebarOpen} />
          <NavItem to="/employees" icon={<UsersIcon size={20} />} label="الموظفين" isOpen={isSidebarOpen} />
          <NavItem to="/master-data" icon={<Database size={20} />} label="البيانات الأساسية" isOpen={isSidebarOpen} />

          <div className="pt-6 pb-2 px-4">
            {isSidebarOpen ? (
              <span className="text-xs font-semibold text-gray-400 uppercase tracking-widest">المالية</span>
            ) : (
              <div className="h-px bg-gray-100 mx-2" />
            )}
          </div>

          <NavItem to="/accounts" icon={<Landmark size={20} />} label="دليل الحسابات" isOpen={isSidebarOpen} />
          <NavItem to="/banking" icon={<Landmark size={20} />} label="البنوك" isOpen={isSidebarOpen} />
          <NavItem to="/inventory" icon={<Package size={20} />} label="الأصول والمخزون" isOpen={isSidebarOpen} />
          <NavItem to="/inventory-batches" icon={<Package size={20} />} label="دفعات المخزون" isOpen={isSidebarOpen} />
          <NavItem to="/employee-attendance" icon={<UsersIcon size={20} />} label="حضور الموظفين" isOpen={isSidebarOpen} />
          <NavItem to="/bank-reconciliation" icon={<Landmark size={20} />} label="تسوية البنك" isOpen={isSidebarOpen} />
          <NavItem to="/journals" icon={<FileText size={20} />} label="قيود اليومية" isOpen={isSidebarOpen} />
          <NavItem to="/invoices" icon={<Receipt size={20} />} label="الفواتير" isOpen={isSidebarOpen} />
          <NavItem to="/payments" icon={<Wallet size={20} />} label="المدفوعات" isOpen={isSidebarOpen} />
          <NavItem to="/reports" icon={<PieChart size={20} />} label="التقارير" isOpen={isSidebarOpen} />
          
          <div className="pt-6 pb-2 px-4">
            {isSidebarOpen ? (
              <span className="text-xs font-semibold text-gray-400 uppercase tracking-widest">الإدارة</span>
            ) : (
              <div className="h-px bg-gray-100 mx-2" />
            )}
          </div>

          <NavItem to="/consolidation" icon={<TrendingUp size={20} />} label="الدمج المالي" isOpen={isSidebarOpen} />
          <NavItem to="/security-events" icon={<Shield size={20} />} label="أحداث الأمان" isOpen={isSidebarOpen} />
          <NavItem to="/audit-logs" icon={<Shield size={20} />} label="سجلات التدقيق" isOpen={isSidebarOpen} />
          <NavItem to="/users" icon={<UsersIcon size={20} />} label="المستخدمين" isOpen={isSidebarOpen} />
          <NavItem to="/roles" icon={<Shield size={20} />} label="الأدوار" isOpen={isSidebarOpen} />
          <NavItem to="/permissions" icon={<Shield size={20} />} label="الصلاحيات" isOpen={isSidebarOpen} />
        </nav>

        {/* Footer / Settings */}
        <div className="p-4 border-t border-gray-100">
          <NavItem to="/settings" icon={<Settings size={20} />} label="الإعدادات" isOpen={isSidebarOpen} />
        </div>
      </aside>

      {/* Main Content */}
      <main className="flex-1 relative overflow-auto bg-[#F8FAFC]">
        {/* Header / Top Bar Area */}
        <header className="h-16 px-8 flex items-center justify-between glass-panel sticky top-0 z-20">
          <div className="flex items-center gap-6 flex-1">
            <h2 className="font-semibold text-gray-600 whitespace-nowrap hidden lg:block">النظام المحاسبي</h2>

            <div className="relative max-w-md w-full group">
              <Search className="absolute right-4 top-1/2 -translate-y-1/2 text-gray-400 group-focus-within:text-blue-600 transition-colors" size={18} />
              <input
                type="text"
                placeholder="بحث سريع في كل النظام..."
                value={searchTerm}
                onChange={(e) => setSearchTerm(e.target.value)}
                className="w-full pr-12 pl-4 py-2 bg-gray-50 border border-gray-100 focus:border-blue-500/30 focus:bg-white rounded-xl outline-none transition-all font-medium text-sm shadow-sm"
              />
            </div>
          </div>

          <div className="flex items-center gap-4">
            {user && (
              <div className="flex items-center gap-3">
                <div className="text-right">
                  <p className="text-sm font-medium text-gray-900">{user.firstName} {user.lastName}</p>
                  <p className="text-xs text-gray-500">{user.email}</p>
                </div>
                <div className="w-10 h-10 bg-gradient-to-br from-blue-600 to-indigo-600 rounded-full flex items-center justify-center text-white font-semibold">
                  {user.firstName.charAt(0)}{user.lastName.charAt(0)}
                </div>
              </div>
            )}
            <button
              onClick={logout}
              className="flex items-center gap-2 px-3 py-2 bg-white/50 hover:bg-white/80 rounded-full border border-white/40 transition-colors"
              title="تسجيل الخروج"
            >
              <LogOut className="w-4 h-4 text-gray-600" />
            </button>
            <div className="flex items-center gap-2 bg-white/50 px-3 py-1.5 rounded-full border border-white/40">
              <span className="w-2 h-2 bg-green-500 rounded-full animate-pulse" />
              <span className="text-sm font-medium">متصل</span>
            </div>
          </div>
        </header>

        {/* Page Content */}
        <div className="p-8">
          <Routes>
            <Route path="/" element={<Dashboard />} />
            <Route path="/companies" element={<Companies />} />
            <Route path="/projects" element={<Projects />} />
            <Route path="/master-data" element={<MasterData />} />
            <Route path="/accounts" element={<ChartOfAccounts />} />
            <Route path="/journals" element={<JournalEntries />} />
            <Route path="/invoices" element={<Invoices />} />
            <Route path="/payments" element={<Payments />} />
            <Route path="/reports" element={<Reports />} />
            <Route path="/employees" element={<Employees />} />
            <Route path="/employee-attendance" element={<EmployeeAttendance />} />
            <Route path="/inventory" element={<AssetsInventory />} />
            <Route path="/inventory-batches" element={<InventoryBatches />} />
            <Route path="/banking" element={<Banking />} />
            <Route path="/bank-reconciliation" element={<BankReconciliation />} />
            <Route path="/security-events" element={<SecurityEvents />} />
            <Route path="/consolidation" element={<Consolidation />} />
            <Route path="/audit-logs" element={<AuditLogs />} />
            <Route path="/users" element={<UsersPage />} />
            <Route path="/roles" element={<Roles />} />
            <Route path="/permissions" element={<Permissions />} />
          </Routes>
        </div>
      </main>
    </>
  );
}

function NavItem({ to, icon, label, isOpen }: { to: string; icon: React.ReactNode; label: string, isOpen: boolean }) {
  return (
    <NavLink
      to={to}
      className={({ isActive }) => `
        flex items-center gap-3 px-4 py-3 rounded-xl transition-all duration-200 group
        ${isActive
          ? 'bg-blue-600 text-white shadow-lg shadow-blue-200 premium-shadow'
          : 'text-gray-500 hover:bg-blue-50 hover:text-blue-600'}
      `}
    >
      <span className={`transition-transform duration-200 ${isOpen ? '' : 'group-hover:scale-110'}`}>
        {icon}
      </span>
      {isOpen && <span className="font-medium">{label}</span>}
      {!isOpen && (
        <div className="absolute right-full mr-2 px-2 py-1 bg-gray-900 text-white text-xs rounded opacity-0 group-hover:opacity-100 pointer-events-none transition-opacity">
          {label}
        </div>
      )}
    </NavLink>
  );
}

export default App;
