import React from 'react';
import {
  Card,
  CardContent,
  Typography,
  List,
  ListItem,
  ListItemText,
  Box,
  Chip,
} from '@mui/material';
import { Mic as MicIcon } from '@mui/icons-material';

const TranscriptionList = ({ transcriptions }) => {
  if (transcriptions.length === 0) {
    return null;
  }

  return (
    <Card>
      <CardContent>
        <Box sx={{ display: 'flex', alignItems: 'center', mb: 2 }}>
          <MicIcon sx={{ mr: 1, color: 'primary.main' }} />
          <Typography variant="h6">
            Transcriptions
          </Typography>
          <Chip
            label={transcriptions.length}
            size="small"
            color="primary"
            sx={{ ml: 1 }}
          />
        </Box>

        <List>
          {transcriptions.map((transcription, index) => (
            <ListItem
              key={index}
              sx={{
                border: '1px solid',
                borderColor: 'divider',
                borderRadius: 2,
                mb: 1,
                backgroundColor: 'background.paper',
              }}
            >
              <ListItemText
                primary={transcription}
                secondary={`Transcription ${index + 1}`}
              />
            </ListItem>
          ))}
        </List>
      </CardContent>
    </Card>
  );
};

export default TranscriptionList;
