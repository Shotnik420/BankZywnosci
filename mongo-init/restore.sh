#!/bin/bash
set -e

if [ -s /backup/backup_bazy.archive ]; then
  echo "Przywracanie bazy BankZywnosciDb z /backup/backup_bazy.archive..."
  mongorestore --drop --archive=/backup/backup_bazy.archive
  echo "Gotowe."
fi
