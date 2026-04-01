import { Outlet } from 'react-router-dom'

export const MainLayout = () => {
  return (
    <div className="min-h-screen bg-gray-50">
      <main>
        <Outlet /> {/* This renders the page content */}
      </main>
    </div>
  )
}
