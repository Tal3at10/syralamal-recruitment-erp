import React, { useState } from 'react';
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query';
import { useParams, useNavigate } from 'react-router-dom';
import { ordersApi } from '../api/orders';
import { Layout } from '../components/layout/Layout';
import { Card } from '../components/common/Card';
import { Loading } from '../components/common/Loading';
import { ErrorMessage } from '../components/common/ErrorMessage';
import { OrderStatus } from '../types';

const statusOptions = [
  { value: OrderStatus.New, label: 'طلب جديد' },
  { value: OrderStatus.Contracted, label: 'تم التعاقد' },
  { value: OrderStatus.CVSelected, label: 'اختيار السيرة الذاتية' },
  { value: OrderStatus.ForeignOffice, label: 'لدى المكتب الخارجي' },
  { value: OrderStatus.Processing, label: 'تحت الإجراء' },
  { value: OrderStatus.FlightBooked, label: 'تم حجز الرحلة' },
  { value: OrderStatus.Arrived, label: 'وصلت العمالة' },
  { value: OrderStatus.Completed, label: 'مكتمل' },
];

export const OrderDetails: React.FC = () => {
  const { id } = useParams<{ id: string }>();
  const navigate = useNavigate();
  const queryClient = useQueryClient();
  const [selectedStatus, setSelectedStatus] = useState<OrderStatus | null>(null);
  const [error, setError] = useState('');

  const { data: order, isLoading } = useQuery({
    queryKey: ['order', id],
    queryFn: () => ordersApi.getById(Number(id)),
  });

  const { data: logs } = useQuery({
    queryKey: ['order-logs', id],
    queryFn: () => ordersApi.getLogs(Number(id)),
  });

  const updateStatusMutation = useMutation({
    mutationFn: (newStatus: OrderStatus) => 
      ordersApi.updateStatus(Number(id), { newStatus }),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: ['order', id] });
      queryClient.invalidateQueries({ queryKey: ['order-logs', id] });
      queryClient.invalidateQueries({ queryKey: ['orders'] });
      setSelectedStatus(null);
      setError('');
    },
    onError: (err: any) => {
      setError(err.response?.data?.message || 'فشل تحديث الحالة');
    },
  });

  const handleUpdateStatus = () => {
    if (selectedStatus !== null) {
      updateStatusMutation.mutate(selectedStatus);
    }
  };

  if (isLoading) return <Layout><Loading /></Layout>;
  if (!order) return <Layout><ErrorMessage message="الطلب غير موجود" /></Layout>;

  return (
    <Layout>
      <div className="order-details-page">
        <div className="page-header">
          <h1 className="page-title">تفاصيل الطلب #{order.orderNumber}</h1>
          <button onClick={() => navigate('/orders')} className="btn btn-outline">
            العودة للطلبات
          </button>
        </div>

        {error && <ErrorMessage message={error} />}

        <div className="details-grid">
          <Card title="معلومات الطلب">
            <div className="info-grid">
              <div className="info-item">
                <span className="info-label">رقم الطلب:</span>
                <span className="info-value">{order.orderNumber}</span>
              </div>
              <div className="info-item">
                <span className="info-label">العميل:</span>
                <span className="info-value">{order.customerName}</span>
              </div>
              <div className="info-item">
                <span className="info-label">الجنسية:</span>
                <span className="info-value">{order.nationality}</span>
              </div>
              <div className="info-item">
                <span className="info-label">المهنة:</span>
                <span className="info-value">{order.occupation}</span>
              </div>
              <div className="info-item">
                <span className="info-label">الموظف المسؤول:</span>
                <span className="info-value">{order.assignedUserName}</span>
              </div>
              <div className="info-item">
                <span className="info-label">المكتب الخارجي:</span>
                <span className="info-value">{order.foreignOfficeName || '-'}</span>
              </div>
              <div className="info-item">
                <span className="info-label">تاريخ الإنشاء:</span>
                <span className="info-value">
                  {new Date(order.createdAt).toLocaleDateString('ar-EG')}
                </span>
              </div>
              <div className="info-item">
                <span className="info-label">الحالة الحالية:</span>
                <span className="info-value">
                  <span className={`status-badge status-${order.status}`}>
                    {order.statusText}
                  </span>
                </span>
              </div>
              {order.notes && (
                <div className="info-item full-width">
                  <span className="info-label">ملاحظات:</span>
                  <span className="info-value">{order.notes}</span>
                </div>
              )}
            </div>
          </Card>

          <Card title="تحديث الحالة">
            <div className="status-update-form">
              <div className="form-group">
                <label htmlFor="status">الحالة الجديدة</label>
                <select
                  id="status"
                  value={selectedStatus ?? ''}
                  onChange={(e) => setSelectedStatus(Number(e.target.value) as OrderStatus)}
                  className="form-select"
                >
                  <option value="">اختر الحالة...</option>
                  {statusOptions.map((option) => (
                    <option key={option.value} value={option.value}>
                      {option.label}
                    </option>
                  ))}
                </select>
              </div>
              <button
                onClick={handleUpdateStatus}
                disabled={selectedStatus === null || updateStatusMutation.isPending}
                className="btn btn-primary btn-block"
              >
                {updateStatusMutation.isPending ? 'جاري التحديث...' : 'تحديث الحالة'}
              </button>
            </div>
          </Card>
        </div>

        <Card title="سجل التغييرات">
          <div className="logs-container">
            {logs?.length === 0 ? (
              <p className="text-center text-muted">لا توجد تغييرات بعد</p>
            ) : (
              <div className="logs-list">
                {logs?.map((log) => (
                  <div key={log.id} className="log-item">
                    <div className="log-status">
                      <span className={`status-badge status-${log.oldStatus}`}>
                        {log.oldStatusText}
                      </span>
                      <span className="log-arrow">←</span>
                      <span className={`status-badge status-${log.newStatus}`}>
                        {log.newStatusText}
                      </span>
                    </div>
                    <div className="log-meta">
                      <span className="log-user">{log.changedByUserName}</span>
                      <span className="log-date">
                        {new Date(log.changedAt).toLocaleString('ar-EG')}
                      </span>
                    </div>
                  </div>
                ))}
              </div>
            )}
          </div>
        </Card>
      </div>
    </Layout>
  );
};
