import { CommonModule } from '@angular/common';
import { Component, OnInit } from '@angular/core';

import { NotificationItem } from '../../models/app.models';
import { AuthService } from '../../services/auth.service';
import { NotificationService } from '../../services/notification.service';

@Component({
  selector: 'app-notifications',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './notifications.component.html'
})
export class NotificationsComponent implements OnInit {
  notifications: NotificationItem[] = [];
  message = '';

  constructor(
    private auth: AuthService,
    private notificationService: NotificationService
  ) {
  }

  ngOnInit(): void {
    this.loadNotifications();
  }

  loadNotifications(): void {
    const userId = this.auth.getCurrentUser()?.userId;

    if (!userId) {
      return;
    }

    this.notificationService.getByUser(userId).subscribe({
      next: (result) => this.notifications = result
    });
  }

  read(notification: NotificationItem): void {
    this.notificationService.markAsRead(notification.id).subscribe({
      next: () => {
        this.message = 'Notification marked as read.';
        this.loadNotifications();
      }
    });
  }

  remove(notification: NotificationItem): void {
    this.notificationService.deleteNotification(notification.id).subscribe({
      next: () => {
        this.message = 'Notification deleted.';
        this.loadNotifications();
      }
    });
  }
}
