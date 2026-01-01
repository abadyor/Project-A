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
import { PermissionGuard } from './components/PermissionGuard';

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
                    <div className="flex h-screen overflow-hidden bg-background text-foreground" dir="rtl">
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
        <div className="flex items-center justify-between p-6 border-b border-gray-100">
          {isSidebarOpen && (
            <h1 className="text-xl font-bold text-transparent truncate bg-gradient-to-l from-blue-600 to-indigo-600 bg-clip-text">
              أنس سيرت للمحاسبة
            </h1>
          )}
          <button
            onClick={() => setSidebarOpen(!isSidebarOpen)}
            className="p-2 text-gray-400 transition-colors rounded-lg hover:bg-accent"
          >
            {isSidebarOpen ? <ChevronLeft size={20} /> : <Menu size={20} />}
          </button>
        </div>

        {/* Navigation */}
        <nav className="flex-1 p-4 space-y-1 overflow-y-auto">
          <PermissionGuard module="Reports" permissionType="View">
            <NavItem to="/" icon={<LayoutDashboard size={20} />} label="لوحة التحكم" isOpen={isSidebarOpen} />
          </PermissionGuard>
          <PermissionGuard module="Companies" permissionType="View">
            <NavItem to="/companies" icon={<Building2 size={20} />} label="الشركات" isOpen={isSidebarOpen} />
          </PermissionGuard>
          <PermissionGuard module="Projects" permissionType="View">
            <NavItem to="/projects" icon={<FolderKanban size={20} />} label="المشاريع" isOpen={isSidebarOpen} />
          </PermissionGuard>
          <PermissionGuard module="Employees" permissionType="View">
            <NavItem to="/employees" icon={<UsersIcon size={20} />} label="الموظفين" isOpen={isSidebarOpen} />
          </PermissionGuard>
          <PermissionGuard module="MasterData" permissionType="View">
            <NavItem to="/master-data" icon={<Database size={20} />} label="البيانات الأساسية" isOpen={isSidebarOpen} />
          </PermissionGuard>

          <div className="px-4 pt-6 pb-2">
            {isSidebarOpen ? (
              <span className="text-xs font-semibold tracking-widest text-gray-400 uppercase">المالية</span>
            ) : (
              <div className="h-px mx-2 bg-gray-100" />
            )}
          </div>

          <PermissionGuard module="ChartOfAccounts" permissionType="View">
            <NavItem to="/accounts" icon={<Landmark size={20} />} label="دليل الحسابات" isOpen={isSidebarOpen} />
          </PermissionGuard>
          <PermissionGuard module="Banks" permissionType="View">
            <NavItem to="/banking" icon={<Landmark size={20} />} label="البنوك" isOpen={isSidebarOpen} />
          </PermissionGuard>
          <PermissionGuard module="Inventory" permissionType="View">
            <NavItem to="/inventory" icon={<Package size={20} />} label="الأصول والمخزون" isOpen={isSidebarOpen} />
          </PermissionGuard>
          <PermissionGuard module="Inventory" permissionType="View">
            <NavItem to="/inventory-batches" icon={<Package size={20} />} label="دفعات المخزون" isOpen={isSidebarOpen} />
          </PermissionGuard>
          <PermissionGuard module="Employees" permissionType="View">
            <NavItem to="/employee-attendance" icon={<UsersIcon size={20} />} label="حضور الموظفين" isOpen={isSidebarOpen} />
          </PermissionGuard>
          <PermissionGuard module="Banks" permissionType="View">
            <NavItem to="/bank-reconciliation" icon={<Landmark size={20} />} label="تسوية البنك" isOpen={isSidebarOpen} />
          </PermissionGuard>
          <PermissionGuard module="GeneralJournals" permissionType="View">
            <NavItem to="/journals" icon={<FileText size={20} />} label="قيود اليومية" isOpen={isSidebarOpen} />
          </PermissionGuard>
          <PermissionGuard module="Invoices" permissionType="View">
            <NavItem to="/invoices" icon={<Receipt size={20} />} label="الفواتير" isOpen={isSidebarOpen} />
          </PermissionGuard>
          <PermissionGuard module="Payments" permissionType="View">
            <NavItem to="/payments" icon={<Wallet size={20} />} label="المدفوعات" isOpen={isSidebarOpen} />
          </PermissionGuard>
          <PermissionGuard module="Reports" permissionType="View">
            <NavItem to="/reports" icon={<PieChart size={20} />} label="التقارير" isOpen={isSidebarOpen} />
          </PermissionGuard>

          <div className="px-4 pt-6 pb-2">
            {isSidebarOpen ? (
              <span className="text-xs font-semibold tracking-widest text-gray-400 uppercase">الإدارة</span>
            ) : (
              <div className="h-px mx-2 bg-gray-100" />
            )}
          </div>

          <PermissionGuard module="Consolidation" permissionType="View">
            <NavItem to="/consolidation" icon={<TrendingUp size={20} />} label="الدمج المالي" isOpen={isSidebarOpen} />
          </PermissionGuard>
          <PermissionGuard module="SecurityEvents" permissionType="View">
            <NavItem to="/security-events" icon={<Shield size={20} />} label="أحداث الأمان" isOpen={isSidebarOpen} />
          </PermissionGuard>
          <PermissionGuard module="AuditLogs" permissionType="View">
            <NavItem to="/audit-logs" icon={<Shield size={20} />} label="سجلات التدقيق" isOpen={isSidebarOpen} />
          </PermissionGuard>
          <PermissionGuard module="Users" permissionType="View">
            <NavItem to="/users" icon={<UsersIcon size={20} />} label="المستخدمين" isOpen={isSidebarOpen} />
          </PermissionGuard>
          <PermissionGuard module="Roles" permissionType="View">
            <NavItem to="/roles" icon={<Shield size={20} />} label="الأدوار" isOpen={isSidebarOpen} />
          </PermissionGuard>
          <PermissionGuard module="Permissions" permissionType="View">
            <NavItem to="/permissions" icon={<Shield size={20} />} label="الصلاحيات" isOpen={isSidebarOpen} />
          </PermissionGuard>
        </nav>

        {/* Footer / Settings */}
        <div className="p-4 border-t border-gray-100">
          <NavItem to="/settings" icon={<Settings size={20} />} label="الإعدادات" isOpen={isSidebarOpen} />
        </div>
      </aside>

      {/* Main Content */}
      <main className="flex-1 relative overflow-auto bg-[#F8FAFC]">
        {/* Header / Top Bar Area */}
        <header className="sticky top-0 z-20 flex items-center justify-between h-16 px-8 glass-panel">
          <div className="flex items-center flex-1 gap-6">
            <h2 className="hidden font-semibold text-gray-600 whitespace-nowrap lg:block">النظام المحاسبي</h2>

            <div className="relative w-full max-w-md group">
              <Search className="absolute text-gray-400 transition-colors -translate-y-1/2 right-4 top-1/2 group-focus-within:text-blue-600" size={18} />
              <input
                type="text"
                placeholder="بحث سريع في كل النظام..."
                value={searchTerm}
                onChange={(e) => setSearchTerm(e.target.value)}
                className="w-full py-2 pl-4 pr-12 text-sm font-medium transition-all border border-gray-100 shadow-sm outline-none bg-gray-50 focus:border-blue-500/30 focus:bg-white rounded-xl"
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
                <div className="flex items-center justify-center w-10 h-10 font-semibold text-white rounded-full bg-gradient-to-br from-blue-600 to-indigo-600">
                  {user.firstName.charAt(0)}{user.lastName.charAt(0)}
                </div>
              </div>
            )}
            <button
              onClick={logout}
              className="flex items-center gap-2 px-3 py-2 transition-colors border rounded-full bg-white/50 hover:bg-white/80 border-white/40"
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
            <Route path="/" element={<PermissionGuard module="Reports" permissionType="View"><Dashboard /></PermissionGuard>} />
            <Route path="/companies" element={<PermissionGuard module="Companies" permissionType="View"><Companies /></PermissionGuard>} />
            <Route path="/projects" element={<PermissionGuard module="Projects" permissionType="View"><Projects /></PermissionGuard>} />
            <Route path="/master-data" element={<PermissionGuard module="MasterData" permissionType="View"><MasterData /></PermissionGuard>} />
            <Route path="/accounts" element={<PermissionGuard module="ChartOfAccounts" permissionType="View"><ChartOfAccounts /></PermissionGuard>} />
            <Route path="/journals" element={<PermissionGuard module="GeneralJournals" permissionType="View"><JournalEntries /></PermissionGuard>} />
            <Route path="/invoices" element={<PermissionGuard module="Invoices" permissionType="View"><Invoices /></PermissionGuard>} />
            <Route path="/payments" element={<PermissionGuard module="Payments" permissionType="View"><Payments /></PermissionGuard>} />
            <Route path="/reports" element={<PermissionGuard module="Reports" permissionType="View"><Reports /></PermissionGuard>} />
            <Route path="/employees" element={<PermissionGuard module="Employees" permissionType="View"><Employees /></PermissionGuard>} />
            <Route path="/employee-attendance" element={<PermissionGuard module="Employees" permissionType="View"><EmployeeAttendance /></PermissionGuard>} />
            <Route path="/inventory" element={<PermissionGuard module="Inventory" permissionType="View"><AssetsInventory /></PermissionGuard>} />
            <Route path="/inventory-batches" element={<PermissionGuard module="Inventory" permissionType="View"><InventoryBatches /></PermissionGuard>} />
            <Route path="/banking" element={<PermissionGuard module="Banks" permissionType="View"><Banking /></PermissionGuard>} />
            <Route path="/bank-reconciliation" element={<PermissionGuard module="Banks" permissionType="View"><BankReconciliation /></PermissionGuard>} />
            <Route path="/security-events" element={<PermissionGuard module="SecurityEvents" permissionType="View"><SecurityEvents /></PermissionGuard>} />
            <Route path="/consolidation" element={<PermissionGuard module="Consolidation" permissionType="View"><Consolidation /></PermissionGuard>} />
            <Route path="/audit-logs" element={<PermissionGuard module="AuditLogs" permissionType="View"><AuditLogs /></PermissionGuard>} />
            <Route path="/users" element={<PermissionGuard module="Users" permissionType="View"><UsersPage /></PermissionGuard>} />
            <Route path="/roles" element={<PermissionGuard module="Roles" permissionType="View"><Roles /></PermissionGuard>} />
            <Route path="/permissions" element={<PermissionGuard module="Permissions" permissionType="View"><Permissions /></PermissionGuard>} />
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
        <div className="absolute px-2 py-1 mr-2 text-xs text-white transition-opacity bg-gray-900 rounded opacity-0 pointer-events-none right-full group-hover:opacity-100">
          {label}
        </div>
      )}
    </NavLink>
  );
}

export default App;
