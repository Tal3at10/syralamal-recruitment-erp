import React from 'react';
import { useQuery } from '@tanstack/react-query';
import { dashboardApi } from '../api/dashboard';
import { Layout } from '../components/layout/Layout';
import { Card } from '../components/common/Card';
import { Loading } from '../components/common/Loading';
import { ErrorMessage } from '../components/common/ErrorMessage';

export const Dashboard: React.FC = () => {
  const { data: stats, isLoading, error } = useQuery({
    queryKey: ['dashboard'],
    queryFn: dashboardApi.getStats,
  });

  if (isLoading) return <Layout><Loading /></Layout>;
  if (error) return <Layout><ErrorMessage message="فشل في تحميل الإحصائيات" /></Layout>;

  return (
    <Layout>
      <div className="dashboard">
        <h1 className="page-title">لوحة التحكم</h1>

        <div className="stats-grid">
          <Card className="stat-card stat-primary">
            <div className="stat-value">{stats?.totalOrders || 0}</div>
            <div className="stat-label">إجمالي الطلبات</div>
          </Card>

          <Card className="stat-card stat-info">
            <div className="stat-value">{stats?.newOrders || 0}</div>
            <div className="stat-label">طلبات جديدة</div>
          </Card>

          <Card className="stat-card stat-warning">
            <div className="stat-value">{stats?.processingOrders || 0}</div>
            <div className="stat-label">تحت الإجراء</div>
          </Card>

          <Card className="stat-card stat-success">
            <div className="stat-value">{stats?.arrivedOrders || 0}</div>
            <div className="stat-label">وصلت</div>
          </Card>
        </div>

        <div className="dashboard-charts">
          <Card title="التوزيع حسب الجنسية" className="chart-card">
            <div className="chart-list">
              {Object.entries(stats?.ordersByNationality || {}).map(([nationality, count]) => (
                <div key={nationality} className="chart-item">
                  <span className="chart-label">{nationality}</span>
                  <span className="chart-value">{count}</span>
                </div>
              ))}
            </div>
          </Card>

          <Card title="التوزيع حسب المكتب الخارجي" className="chart-card">
            <div className="chart-list">
              {Object.entries(stats?.ordersByOffice || {}).map(([office, count]) => (
                <div key={office} className="chart-item">
                  <span className="chart-label">{office}</span>
                  <span className="chart-value">{count}</span>
                </div>
              ))}
            </div>
          </Card>
        </div>
      </div>
    </Layout>
  );
};
